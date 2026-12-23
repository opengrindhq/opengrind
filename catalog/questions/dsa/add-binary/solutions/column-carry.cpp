#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string addBinary(string a, string b) {
        int i = (int)a.size() - 1, j = (int)b.size() - 1, carry = 0;
        string digits;
        while (i >= 0 || j >= 0 || carry) {
            int x = 0, y = 0;
            if (i >= 0) {
                x = a[i--] - '0';
            }
            if (j >= 0) {
                y = b[j--] - '0';
            }
            int total = x + y + carry;
            int digit = total % 2;
            carry = total / 2;
            digits.push_back(digit ? '1' : '0');
        }
        reverse(digits.begin(), digits.end());
        return digits;
    }
};
