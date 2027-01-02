#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string largestPalindrome(int n, int k) {
        int half = n / 2;
        // The free digits: the first half, and the middle digit when n is odd.
        vector<int> digits(n - half, 9);
        while (digits[0] > 0) {  // no leading zero
            string number;
            for (int d : digits) number += char('0' + d);
            for (int i = half - 1; i >= 0; i--) number += char('0' + digits[i]);
            int rest = 0;
            for (char ch : number) rest = (rest * 10 + (ch - '0')) % k;
            if (rest == 0) return number;
            // Count the free digits down by one.
            int i = (int)digits.size() - 1;
            while (digits[i] == 0) {
                digits[i] = 9;
                i--;
            }
            digits[i]--;
        }
        return "";
    }
};
