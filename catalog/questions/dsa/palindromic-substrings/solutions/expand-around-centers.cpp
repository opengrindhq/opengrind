#include <string>
using namespace std;

class Solution {
public:
    int countSubstrings(string s) {
        int n = (int)s.size();
        int total = 0;
        // Middle 2k is letter k; middle 2k+1 is the gap between letters k and k+1.
        for (int center = 0; center < 2 * n - 1; center++) {
            int left = center / 2;
            int right = left + center % 2;
            int lo = left, hi = right;
            int found = 0;  // palindromes with this middle
            while (lo >= 0 && hi < n && s[lo] == s[hi]) {
                found++;
                lo--;
                hi++;
            }
            total += found;
        }
        return total;
    }
};
