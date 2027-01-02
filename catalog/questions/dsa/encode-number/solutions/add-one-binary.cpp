#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string encodeNumber(int num) {
        long long rest = (long long)num + 1;
        string digits;
        while (rest > 1) {  // the last 1 left is the leading digit, which the code leaves out
            int digit = rest % 2;
            digits += char('0' + digit);
            rest /= 2;
        }
        reverse(digits.begin(), digits.end());  // the last digit was found first
        return digits;
    }
};
