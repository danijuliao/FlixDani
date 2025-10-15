using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fnGetAllMovies
{
    internal class MovieResult
    {
        public required string id { get; set; }

        public required string title { get; set; }

        public required int year { get; set; }

        public required string video { get; set; }

        public required string thumb { get; set; }
    }


}