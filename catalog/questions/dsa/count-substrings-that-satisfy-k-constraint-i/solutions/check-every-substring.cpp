#include <string>
using namespace std;

class Solution {
public:
    int countKConstraintSubstrings(string s, int k) {
        int n = s.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int zeros = 0, ones = 0;
            int good = 0;  // good substrings that begin at start
            for (int end = start; end < n; end++) {
                if (s[end] == '0') {
                    zeros++;
                } else {
                    ones++;
                }
                if (zeros <= k || ones <= k) {  // one limit is enough
                    good++;
                }
            }
            total += good;
        }
        return total;
    }
};
