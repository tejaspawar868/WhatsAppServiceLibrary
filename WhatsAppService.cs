using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace WhatsAppServiceLibrary
{
    public class WhatsAppService
    {
        private readonly string _accessToken;  // WhatsApp API Access Token
        private readonly string _phoneNumberId; // WhatsApp Business Phone Number ID

        /// <summary>
        /// Constructor to initialize WhatsApp API credentials.
        /// </summary>
        /// <param name="accessToken">Your WhatsApp API access token.</param>
        /// <param name="phoneNumberId">Your WhatsApp Business phone number ID.</param>
        public WhatsAppService(string accessToken, string phoneNumberId)
        {
            _accessToken = accessToken;
            _phoneNumberId = phoneNumberId;
        }

        /// <summary>
        /// Sends a plain text message via WhatsApp API.
        /// </summary>
        /// <param name="to">Recipient's phone number (with country code).</param>
        /// <param name="message">Text message content.</param>
        /// <returns>API response as a string.</returns>
        public async Task<string> SendMessageAsync(string to, string message)
        {
            string url = $"https://graph.facebook.com/v17.0/{_phoneNumberId}/messages";

            var payload = new
            {
                messaging_product = "whatsapp",
                to = to,
                type = "text",
                text = new { body = message }
            };

            return await SendRequestAsync(url, payload);
        }

        /// <summary>
        /// Sends an image, document, or video via WhatsApp API.
        /// </summary>
        /// <param name="to">Recipient's phone number (with country code).</param>
        /// <param name="mediaUrl">Public URL of the media file.</param>
        /// <param name="mediaType">Type of media (image, video, document).</param>
        /// <returns>API response as a string.</returns>
        public async Task<string> SendMediaMessageAsync(string to, string mediaUrl, string mediaType)
        {
            string url = $"https://graph.facebook.com/v17.0/{_phoneNumberId}/messages";

            var payload = new
            {
                messaging_product = "whatsapp",
                to = to,
                type = mediaType,
                media = new { link = mediaUrl }
            };

            return await SendRequestAsync(url, payload);
        }

        /// <summary>
        /// Sends a message using a pre-approved WhatsApp template.
        /// </summary>
        /// <param name="to">Recipient's phone number.</param>
        /// <param name="templateName">WhatsApp template name.</param>
        /// <param name="languageCode">Template language code.</param>
        /// <param name="parameters">Array of template parameters.</param>
        /// <returns>API response as a string.</returns>
        public async Task<string> SendTemplateMessageAsync(string to, string templateName, string languageCode, string[] parameters)
        {
            string url = $"https://graph.facebook.com/v17.0/{_phoneNumberId}/messages";

            var payload = new
            {
                messaging_product = "whatsapp",
                to = to,
                type = "template",
                template = new
                {
                    name = templateName,
                    language = new { code = languageCode },
                    components = new[]
                    {
                        new
                        {
                            type = "body",
                            parameters = GetTemplateParameters(parameters)
                        }
                    }
                }
            };

            return await SendRequestAsync(url, payload);
        }

        /// <summary>
        /// Sends a WhatsApp interactive message with buttons.
        /// </summary>
        /// <param name="to">Recipient's phone number.</param>
        /// <param name="message">Message text.</param>
        /// <param name="buttonText">Button text.</param>
        /// <param name="buttonPayload">Payload when the button is clicked.</param>
        /// <returns>API response as a string.</returns>
        public async Task<string> SendInteractiveMessageAsync(string to, string message, string buttonText, string buttonPayload)
        {
            string url = $"https://graph.facebook.com/v17.0/{_phoneNumberId}/messages";

            var payload = new
            {
                messaging_product = "whatsapp",
                to = to,
                type = "interactive",
                interactive = new
                {
                    type = "button",
                    body = new { text = message },
                    action = new
                    {
                        buttons = new[]
                        {
                            new
                            {
                                type = "reply",
                                reply = new { title = buttonText, id = buttonPayload }
                            }
                        }
                    }
                }
            };

            return await SendRequestAsync(url, payload);
        }

        /// <summary>
        /// Helper function to send an HTTP POST request to WhatsApp API.
        /// </summary>
        /// <param name="url">API endpoint URL.</param>
        /// <param name="payload">JSON payload to send.</param>
        /// <returns>API response as a string.</returns>
        private async Task<string> SendRequestAsync(string url, object payload)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(url, content);
                return await response.Content.ReadAsStringAsync();
            }
        }

        /// <summary>
        /// Converts an array of template parameters into WhatsApp template format.
        /// </summary>
        /// <param name="parameters">Array of parameters.</param>
        /// <returns>Formatted template parameter objects.</returns>
        private object[] GetTemplateParameters(string[] parameters)
        {
            var paramList = new object[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                paramList[i] = new { type = "text", text = parameters[i] };
            }
            return paramList;
        }
    }
}
