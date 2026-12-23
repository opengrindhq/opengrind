#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    string fractionToDecimal(int numerator, int denominator) {
        if (numerator == 0) return "0";
        string sign = ((numerator < 0) != (denominator < 0)) ? "-" : "";
        long long num = numerator < 0 ? -(long long)numerator : numerator;
        long long den = denominator < 0 ? -(long long)denominator : denominator;
        long long whole = num / den;
        long long leftover = num % den;
        string result = sign + to_string(whole);
        if (leftover == 0) return result;
        string digits;
        unordered_map<long long, size_t> position;
        while (leftover != 0 && !position.count(leftover)) {
            position[leftover] = digits.size();
            long long amount = leftover * 10;
            long long digit = amount / den;
            digits.push_back(char('0' + digit));
            leftover = amount % den;
        }
        if (leftover != 0) {
            size_t start = position[leftover];
            return result + "." + digits.substr(0, start) + "(" + digits.substr(start) + ")";
        }
        return result + "." + digits;
    }
};
