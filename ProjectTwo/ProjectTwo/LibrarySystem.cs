using System;

namespace LibrarySystem
{
    record BookRecord(string Title, string Author);

    class Library
    {
        private BookRecord[] books = new BookRecord[5];

        public BookRecord this[int index]
        {
            get
            {
                if (index < 0 || index >= books.Length)
                    throw new IndexOutOfRangeException("Error: Book index out of range");
                return books[index];
            }
            set
            {
                if (index < 0 || index >= books.Length)
                    throw new IndexOutOfRangeException("Error: Book index out of range");
                books[index] = value;
            }
        }
    }
}

