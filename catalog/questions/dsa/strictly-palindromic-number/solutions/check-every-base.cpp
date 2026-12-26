#include <vector>
using namespace std;

class Solution {
public:
    bool isStrictlyPalindromic(int n) {
        for (int base = 2; base < n - 1; base++) {
            // The remainders are the digits of n in this base, last digit first.
            vector<int> digits;
            int m = n;
            while (m > 0) {
                int digit = m % base;
                digits.push_back(digit);
                m /= base;
            }
            vector<int> written(digits.rbegin(), digits.rend());
            if (digits != written) return false;
        }
        return true;
    }
};
