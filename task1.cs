using System;
using System.Text;

class Ieee754
{
    public static string FloatToBinary(float number, bool pretty = false)
    {
        bool isNegative = number < 0 || (number == 0f && float.IsNegativeInfinity(1f / number));
        uint sign = isNegative ? 1u : 0u;

        if (float.IsNaN(number))
        {
            uint nanBits = (255u << 23) | 1u;
            return pretty ? FormatPretty(nanBits) : ToBinaryString(nanBits);
        }

        float n = Math.Abs(number);

        if (n == 0f)
        {
            uint zeroBits = sign << 31;
            return pretty ? FormatPretty(zeroBits) : ToBinaryString(zeroBits);
        }

        if (float.IsInfinity(n))
        {
            uint infBits = (sign << 31) | (255u << 23);
            return pretty ? FormatPretty(infBits) : ToBinaryString(infBits);
        }

        int exponent = 0;
        double mantissaValue = n;

        while (mantissaValue >= 2.0)
        {
            mantissaValue /= 2.0;
            exponent++;
        }

        while (mantissaValue < 1.0)
        {
            mantissaValue *= 2.0;
            exponent--;
        }

        int biasedExponent = exponent + 127;

        if (biasedExponent <= 0)
        {
            double subnormalValue = n / Math.Pow(2, -149);
            uint mantissaBits = RoundToUInt(subnormalValue);

            uint bits = (sign << 31) | mantissaBits;
            return pretty ? FormatPretty(bits) : ToBinaryString(bits);
        }

        double fraction = mantissaValue - 1.0;
        double exactMantissa = fraction * Math.Pow(2, 23);
        uint normalMantissaBits = RoundToUInt(exactMantissa);

        if (normalMantissaBits == (1u << 23))
        {
            normalMantissaBits = 0;
            biasedExponent++;
        }

        if (biasedExponent >= 255)
        {
            uint infBits = (sign << 31) | (255u << 23);
            return pretty ? FormatPretty(infBits) : ToBinaryString(infBits);
        }

        uint result =
            (sign << 31) |
            ((uint)biasedExponent << 23) |
            normalMantissaBits;

        return pretty ? FormatPretty(result) : ToBinaryString(result);
    }

    public static float BinaryToFloat(string binaryString)
    {
        string cleaned = CleanBinaryString(binaryString);

        if (cleaned.Length != 32)
        {
            throw new ArgumentException("Տողը պետք է պարունակի ճիշտ 32 բիթ։");
        }

        foreach (char c in cleaned)
        {
            if (c != '0' && c != '1')
            {
                throw new ArgumentException("Տողը պետք է պարունակի միայն 0 և 1։");
            }
        }

        int sign = cleaned[0] == '1' ? -1 : 1;

        int biasedExponent = 0;

        for (int i = 1; i <= 8; i++)
        {
            biasedExponent = biasedExponent * 2 + (cleaned[i] - '0');
        }

        uint mantissaBits = 0;

        for (int i = 9; i < 32; i++)
        {
            mantissaBits = mantissaBits * 2 + (uint)(cleaned[i] - '0');
        }

        if (biasedExponent == 0)
        {
            if (mantissaBits == 0)
            {
                return sign == 1 ? 0.0f : -0.0f;
            }

            double subnormalMantissa = mantissaBits / Math.Pow(2, 23);
            double subnormalResult = sign * subnormalMantissa * Math.Pow(2, -126);

            return (float)subnormalResult;
        }

        if (biasedExponent == 255)
        {
            if (mantissaBits == 0)
            {
                return sign == 1 ? float.PositiveInfinity : float.NegativeInfinity;
            }

            return float.NaN;
        }

        int exponent = biasedExponent - 127;
        double mantissa = 1.0 + mantissaBits / Math.Pow(2, 23);
        double result = sign * mantissa * Math.Pow(2, exponent);

        return (float)result;
    }

    private static string ToBinaryString(uint value)
    {
        char[] result = new char[32];

        for (int i = 31; i >= 0; i--)
        {
            uint mask = 1u << i;
            result[31 - i] = (value & mask) != 0 ? '1' : '0';
        }

        return new string(result);
    }

    private static string FormatPretty(uint value)
    {
        string binary = ToBinaryString(value);

        string sign = binary.Substring(0, 1);
        string exponent = binary.Substring(1, 8);
        string mantissa = binary.Substring(9, 23);

        return sign + " | " + exponent + " | " + mantissa;
    }

    private static string CleanBinaryString(string input)
    {
        StringBuilder sb = new StringBuilder();

        foreach (char c in input)
        {
            if (c != ' ' && c != '|' && c != '_')
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }

    private static uint RoundToUInt(double value)
    {
        double floor = Math.Floor(value);
        double fraction = value - floor;

        if (fraction > 0.5)
        {
            return (uint)(floor + 1);
        }

        if (fraction < 0.5)
        {
            return (uint)floor;
        }

        uint floorUInt = (uint)floor;

        if (floorUInt % 2 == 0)
        {
            return floorUInt;
        }

        return floorUInt + 1;
    }
}