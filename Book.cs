using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Assignment05
{
    internal class Book
    {
        private string password= "secret";
       internal int copiesInStock = 5;
        public string Title;
        public Genre BookGenre { get; set; }
    }
}
