using System;

public static class BigNumber
{
    private static string Clean(string s)
    {
        if (s == null || s == "")
            return "0";

        string result = "";
        bool leadingZero = true;

        foreach (char c in s)
        {
            if (c < '0' || c > '9')
                return "0";

            if (leadingZero && c == '0')
                continue;

            leadingZero = false;
            result += c;
        }

        return result == "" ? "0" : result;
    }

    public static string Add(string a, string b)
    {
        a = Clean(a);
        b = Clean(b);

        string result = "";
        int carry = 0;

        int i = a.Length - 1;
        int j = b.Length - 1;

        while (i >= 0 || j >= 0 || carry > 0)
        {
            int digitA = (i >= 0) ? (a[i] - '0') : 0;
            int digitB = (j >= 0) ? (b[j] - '0') : 0;

            int sum  = digitA + digitB + carry;
            carry    = sum / 10;
            result   = (sum % 10) + result;

            i--;
            j--;
        }

        return result;
    }

    public static string Subtract(string a, string b)
    {
        a = Clean(a);
        b = Clean(b);

        string result = "";
        int borrow = 0;

        int i = a.Length - 1;
        int j = b.Length - 1;

        while (i >= 0)
        {
            int digitA = a[i] - '0';
            int digitB = (j >= 0) ? (b[j] - '0') : 0;

            int diff = digitA - digitB - borrow;

            if (diff < 0)
            {
                diff  += 10;
                borrow = 1;
            }
            else
            {
                borrow = 0;
            }

            result = diff + result;

            i--;
            j--;
        }

        return Clean(result);
    }

    public static string Multiply(string a, string b)
    {
        a = Clean(a);
        b = Clean(b);

        if (a == "0" || b == "0")
            return "0";

        string total = "0";

        for (int j = b.Length - 1; j >= 0; j--)
        {
            int digitB = b[j] - '0';
            int shift  = b.Length - 1 - j;

            string row    = "";
            int    carry  = 0;

            for (int i = a.Length - 1; i >= 0; i--)
            {
                int digitA  = a[i] - '0';
                int product = digitA * digitB + carry;
                carry       = product / 10;
                row         = (product % 10) + row;
            }

            if (carry > 0)
                row = carry + row;

            for (int s = 0; s < shift; s++)
                row += "0";

            total = Add(total, row);
        }

        return total;
    }
}
