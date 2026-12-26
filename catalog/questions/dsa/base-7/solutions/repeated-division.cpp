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
            long long digit = n % 7;  // left over once the full packs of 7 are made
            digits.push_back(static_cast<char>('0' + digit));
            n /= 7;  // the full packs, to be packed in their turn
        }
        if (negative) digits.push_back('-');
        reverse(digits.begin(), digits.end());
        return digits;
    }
};
