#include <string>
using namespace std;

class Solution {
public:
    string addStrings(string num1, string num2) {
        int i = (int)num1.size() - 1, j = (int)num2.size() - 1, carry = 0;
        string result;
        while (i >= 0 || j >= 0 || carry) {
            int x = 0, y = 0;
            if (i >= 0) x = num1[i--] - '0';
            if (j >= 0) y = num2[j--] - '0';
            int total = x + y + carry;
            int digit = total % 10;
            carry = total / 10;
            // Adding to the front copies the answer each time, which is what makes this quadratic.
            result = string(1, (char)('0' + digit)) + result;
        }
        return result;
    }
};
