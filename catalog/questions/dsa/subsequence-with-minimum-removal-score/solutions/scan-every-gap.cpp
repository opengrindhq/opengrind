#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumScore(string s, string t) {
        int n = s.size(), m = t.size();

        // pre[a] is the earliest position in s where the first a characters of t can end.
        vector<int> pre = {-1};
        int p = 0;
        for (int i = 0; i < m; i++) {
            while (p < n && s[p] != t[i]) p++;
            if (p == n) break;
            pre.push_back(p);
            p++;
        }

        // suf[b] is the latest position in s where t[b:] can start, or -2 if it cannot fit at all.
        vector<int> suf(m + 1, -2);
        suf[m] = n;
        int q = n - 1;
        for (int j = m - 1; j >= 0; j--) {
            while (q >= 0 && s[q] != t[j]) q--;
            if (q < 0) break;
            suf[j] = q;
            q--;
        }

        // For each kept prefix, try every possible start of the kept suffix from the left, until one fits.
        int best = m;
        for (int a = 0; a < (int)pre.size(); a++) {
            int end = pre[a];
            for (int b = a; b <= m; b++) {
                int start = suf[b];
                if (start > end) {
                    int gap = b - a;
                    best = min(best, gap);
                    break;
                }
            }
        }
        return best;
    }
};
