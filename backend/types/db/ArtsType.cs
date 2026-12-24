using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace backend.types.db
{
    public class ArtsType
    {
        /// <summary>
        /// The ID of the submitted artpiece.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; init; }

        /// <summary>
        /// The name of the person who made this artpiece.
        /// </summary>
        [JsonPropertyName("author")]
        public required string AuthorName { get; set; }

        /// <summary>
        /// The title of the artpiece.
        /// </summary>
        [JsonPropertyName("title")]
        public required string Title { get; set; }

        /// <summary>
        /// The description of the artpiece.
        /// </summary>
        [JsonPropertyName("description")]
        public required string Description { get; set; }

        /// <summary>
        /// The Identifier of the file that is tied to this artpiece.
        /// </summary>
        [JsonPropertyName("file_identifier")]
        public required Guid FileIdentifier { get; set; }
    }
}
