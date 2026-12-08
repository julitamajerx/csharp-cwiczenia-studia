using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    record TodoItem(string Title, bool IsDone, DateTime CreatedAt);
}
