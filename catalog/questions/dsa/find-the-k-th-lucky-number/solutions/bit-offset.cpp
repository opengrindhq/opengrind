#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string kthLuckyNumber(int k) {
        long long place = (long long)k + 1;
        string digits;
        while (place > 1) {
            char digit = place % 2 == 1 ? '7' : '4';
            digits += digit;
            place /= 2;
        }
        reverse(digits.begin(), digits.end());
        return digits;
    }
};
