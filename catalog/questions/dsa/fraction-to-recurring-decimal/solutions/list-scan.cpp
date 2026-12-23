#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string fractionToDecimal(int numerator, int denominator) {
        if (numerator == 0) return "0";
        string sign = ((numerator < 0) != (denominator < 0)) ? "-" : "";
        long long num = numerator < 0 ? -(long long)numerator : numerator;
        long long den = denominator < 0 ? -(long long)denominator : denominator;
        long long whole = num / den;
        long long first = num % den;
        string result = sign + to_string(whole);
        if (first == 0) return result;
        string digits;
        vector<long long> seen;
        long long leftover = first;
        while (leftover != 0 && find(seen.begin(), seen.end(), leftover) == seen.end()) {
            seen.push_back(leftover);
            long long amount = leftover * 10;
            long long digit = amount / den;
            digits.push_back(char('0' + digit));
            leftover = amount % den;
        }
        if (leftover != 0) {
            size_t start = find(seen.begin(), seen.end(), leftover) - seen.begin();
            return result + "." + digits.substr(0, start) + "(" + digits.substr(start) + ")";
        }
        return result + "." + digits;
    }
};
