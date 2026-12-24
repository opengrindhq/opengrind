#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    bool oneEditDistance(string s, string t) {
        int n = s.size(), m = t.size();
        if (n - m > 1 || m - n > 1) return false;
        if (n > m) {
            swap(s, t);
            swap(n, m);
        }
        if (n == m) {
            // Try each position k as the one replacement: every other position must match.
            for (int k = 0; k < n; k++) {
                int x = 0;
                while (x < n && (x == k || s[x] == t[x])) x++;
                if (x == n && s[k] != t[k]) return true;
            }
            return false;
        }
        // t has one extra character: try dropping each one, and compare what is kept with s.
        for (int k = 0; k < m; k++) {
            int x = 0;
            while (x < n) {
                char kept = x < k ? t[x] : t[x + 1];
                if (kept != s[x]) break;
                x++;
            }
            if (x == n) return true;
        }
        return false;
    }
};
