#include <string>
using namespace std;

class Solution {
public:
    int countSubstrings(string s, string t) {
        int n = s.size(), m = t.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int matched = 0;
            int end = n;
            for (int r = start; r < n; r++) {
                if (s[r] == t[matched]) {
                    matched++;
                    if (matched == m) {
                        end = r;
                        break;
                    }
                }
            }
            int good = end - start;
            total += good;
        }
        return total;
    }
};
