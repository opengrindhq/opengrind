#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string convertToBase7(int num) {
        if (num == 0) return "0";
        bool negative = num < 0;
        long long n = negative ? -(long long)num : (long long)num;
        string digits;
        while (n > 0) {
            digits.push_back(static_cast<char>('0' + n % 7));
            n /= 7;
        }
        if (negative) digits.push_back('-');
        reverse(digits.begin(), digits.end());
        return digits;
    }
};
