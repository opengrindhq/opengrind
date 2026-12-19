#include <string>
using namespace std;

class Solution {
public:
    int countSubstrings(string s) {
        int n = (int)s.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                // Walk in from both ends while the two letters match.
                int lo = start, hi = end;
                while (lo < hi && s[lo] == s[hi]) {
                    lo++;
                    hi--;
                }
                if (lo >= hi) {
                    total++;
                }
            }
        }
        return total;
    }
};
