#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int myAtoi(string s) {
        size_t i = 0, n = s.size();
        while (i < n && s[i] == ' ') i++;
        int sign = 1;
        string digits;
        if (i < n && (s[i] == '+' || s[i] == '-')) {
            sign = s[i] == '-' ? -1 : 1;
            i++;
        }
        while (i < n && s[i] >= '0' && s[i] <= '9') {
            digits.push_back(s[i]);
            i++;
        }
        if (digits.empty()) return 0;
        // A double holds 200 digits. It is exact up to 2^53, and a rounded number is far past the range anyway.
        double number = stod(digits);
        double answer = max(-2147483648.0, min(sign * number, 2147483647.0));
        return (int)answer;
    }
};
