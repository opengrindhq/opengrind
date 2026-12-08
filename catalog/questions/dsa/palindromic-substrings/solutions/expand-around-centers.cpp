#include <string>
using namespace std;

class Solution {
public:
    int countSubstrings(string s) {
        int n = (int)s.size();
        int total = 0;
        // Even centers sit on a letter; odd centers sit between two letters.
        for (int center = 0; center < 2 * n - 1; center++) {
            int lo = center / 2;
            int hi = lo + center % 2;
            while (lo >= 0 && hi < n && s[lo] == s[hi]) {
                total++;
                lo--;
                hi++;
            }
        }
        return total;
    }
};
