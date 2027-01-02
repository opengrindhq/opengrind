#include <string>
using namespace std;

class Solution {
public:
    int minStartingIndex(string s, string pattern) {
        int n = s.size(), m = pattern.size();
        for (int start = 0; start + m <= n; start++) {
            int first = m;  // where the first different letter is; m while there is none
            int k = 0;
            while (k < m) {
                if (s[start + k] != pattern[k]) {
                    if (first < m) break;  // a second difference: this start fails
                    first = k;
                }
                k++;
            }
            if (k == m) return start;
        }
        return -1;
    }
};
