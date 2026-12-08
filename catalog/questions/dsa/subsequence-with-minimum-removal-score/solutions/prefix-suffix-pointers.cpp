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
        for (int a = 0; a < m; a++) {
            while (p < n && s[p] != t[a]) p++;
            if (p == n) break;
            pre.push_back(p);
            p++;
        }

        // suf[b] is the latest position in s where t[b:] can start, or -2 if it cannot fit at all.
        vector<int> suf(m + 1, -2);
        suf[m] = n;
        p = n - 1;
        for (int b = m - 1; b >= 0; b--) {
            while (p >= 0 && s[p] != t[b]) p--;
            if (p < 0) break;
            suf[b] = p;
            p--;
        }

        // Keep t[:a] and t[b:], delete t[a:b]. Both a and the smallest valid b only move right.
        int best = m, b = 0;
        for (int a = 0; a < (int)pre.size(); a++) {
            b = max(b, a);
            while (suf[b] <= pre[a]) b++;
            best = min(best, b - a);
        }
        return best;
    }
};
