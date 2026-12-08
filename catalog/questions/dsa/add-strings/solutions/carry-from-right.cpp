#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string addStrings(string num1, string num2) {
        int i = (int)num1.size() - 1, j = (int)num2.size() - 1, carry = 0;
        string digits;
        while (i >= 0 || j >= 0 || carry) {
            int total = carry;
            if (i >= 0) total += num1[i--] - '0';
            if (j >= 0) total += num2[j--] - '0';
            digits.push_back('0' + total % 10);
            carry = total / 10;
        }
        reverse(digits.begin(), digits.end());
        return digits;
    }
};
