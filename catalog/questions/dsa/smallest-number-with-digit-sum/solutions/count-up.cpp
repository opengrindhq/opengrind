#include <string>
using namespace std;

class Solution {
public:
    string smallestNumberWithDigitSum(int n, int k) {
        string digits(n, '0');
        digits[0] = '1';
        while (true) {
            string number = digits;
            int total = 0;
            for (char d : digits) total += d - '0';
            if (total == k) return number;
            // Add one: 9s at the end turn to 0, and the digit before them goes up.
            int i = n - 1;
            while (i >= 0 && digits[i] == '9') {
                digits[i] = '0';
                i--;
            }
            if (i < 0) return "-1";
            digits[i]++;
        }
    }
};
