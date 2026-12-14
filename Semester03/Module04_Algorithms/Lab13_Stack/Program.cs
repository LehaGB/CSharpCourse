Console.WriteLine(IsValid("(())"));   
Console.WriteLine(IsValid("(()"));    
Console.WriteLine(IsValid(")("));
Console.WriteLine(IsValid(""));
Console.WriteLine(IsValid("()()"));



bool IsValid(string s)
{
    Stack<char> stack = new Stack<char>();
    foreach (char c in s)
    {
        if(c == '(')
        {
            stack.Push(c);
        }
        else if(c == ')')
        {
            if(stack.Count == 0)
            {
                return false;
            }
            stack.Pop();
        }
    }
    return stack.Count == 0;
}
