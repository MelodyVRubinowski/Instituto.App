using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Common.Responses
{
    public class Response<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }
    }
}