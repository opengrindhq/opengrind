#include <string>
using namespace std;

class Solution {
public:
    int countMatches(const string& s, const string& u) {
        int n = s.size(), m = u.size();
        int count = 0;
        for (int start = 0; start + m <= n; start++) {
            // The first place where the window and u differ.
            int p = 0;
            while (p < m && s[start + p] == u[p]) p++;

            // Only a swap of that letter with the next one can repair it. The rest must already agree.
            int end = p;
            if (p + 1 < m && s[start + p] == u[p + 1] && s[start + p + 1] == u[p]) {
                end = p + 2;
                while (end < m && s[start + end] == u[end]) end++;
            }

            if (end == m) count++;
        }
        return count;
    }
};
