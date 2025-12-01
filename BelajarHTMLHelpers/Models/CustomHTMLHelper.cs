using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace HTML_HELPER.Models
{
    public static class CustomHTMLHelper
    {
      
        public static IHtmlContent Image(this IHtmlHelper htmlHelper, string src, string alt, object? htmlAttributes = null)
        {
            var imgTag = new TagBuilder("img");
            imgTag.Attributes.Add("src", src);
            imgTag.Attributes.Add("alt", alt);
            if (htmlAttributes != null)
            {
                var attributes = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);
                imgTag.MergeAttributes(attributes);
            }

            return imgTag;
        }
    }
}