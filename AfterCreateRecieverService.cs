using Vitro.Server.Core.CfgConstants.Site;
using Vitro.Server.Core.Models;
using Vitro.Server.Core.Services;
using System.Text.Json;

namespace Vitro.Server.External
{
    // Триггер срабатывает после создания элемента определенного типа.
    internal class AfterCreateReceiverService : IItemEventReceiverAfterCreateService
    {
        private readonly Guid CompanyContentTypeId = new("82d67c77-76b0-49c0-a0ac-9742c2cffaba");
        private readonly Guid CompanyTypeContentTypeId = new("60f8b785-8dc6-42a0-8630-00599b2ee673");
        private readonly Guid ObjectListId = new("6c2ff24b-35ff-4b0d-903d-94a75c3b6ed2");
        private readonly Guid CustomerContentTypeId = new("97e559b5-fd46-4990-9f17-c41dd350336a");

        private readonly ISecurityService _securityService;

        public AfterCreateReceiverService(ISecurityService securityService)
        {
            _securityService = securityService;
        }

        public void Process(IItem item)
        {
            // Логика для первого контентного типа (Компания)
            if (item.ContentTypeId == CompanyContentTypeId && item.GetLookupId("company_type_link") == CompanyTypeContentTypeId)
            {
                ProcessCompanyCreation(item);
            }
        }

        private void SendApiUpdateRequest(string requestUrl, string itemListJson)
        {
            using var client = new HttpClient();
            using (var request = new HttpRequestMessage(HttpMethod.Post, requestUrl))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(_securityService.SecuritySession.Token);

                using var content = new MultipartFormDataContent();
                content.Add(new StringContent(itemListJson), "itemListJson");

                request.Content = content;
                client.Send(request);
            }
        }

        private void ProcessCompanyCreation(IItem item)
        {
            // Реализация логики ресивера
            try
            {   
                var requestUrl = string.Concat(Portal.Url, "/api/item/update");

                // Подготавливаем данные для создания элемента на основе текущего item
                var newItemData = new
                {
                    list_id = ObjectListId,
                    content_type_id = CustomerContentTypeId,
                    parent_id = ObjectListId,
                    name = item.GetValueAsString("name"),
                    company_customer_lookup = item.Id,
                };

                var itemListJson = JsonSerializer.Serialize(new[] { newItemData });

                SendApiUpdateRequest(requestUrl, itemListJson);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при создании объекта: {ex.Message}");
            }
        }
    }
}