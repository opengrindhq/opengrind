#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool targets(const vector<vector<int>>& after, int f, int start, vector<int>& need) {
        for (int e = 0; e < 10; e++) {
            int avail = after[e][start];
            if (e == f) {
                if (avail == 0) return false;
                need[e] = avail % 2 == 1 ? avail : avail - 1;
            } else {
                need[e] = avail - avail % 2;
            }
        }
        return true;
    }

    string largestEvenSubsequence(string digits) {
        int n = digits.size();
        vector<vector<int>> pos(10);
        for (int i = 0; i < n; i++) pos[digits[i] - '0'].push_back(i);
        vector<vector<int>> after(10, vector<int>(n + 1, 0));
        for (int i = n - 1; i >= 0; i--) {
            for (int e = 0; e < 10; e++) after[e][i] = after[e][i + 1];
            after[digits[i] - '0'][i]++;
        }
        vector<int> need(10, 0);
        int bestDigit = -1, bestLen = 0;
        for (int f = 9; f >= 1; f--) {
            if (pos[f].empty()) continue;
            if (!targets(after, f, pos[f][0] + 1, need)) continue;
            int len = 1;
            for (int x : need) len += x;
            if (len > bestLen) {
                bestDigit = f;
                bestLen = len;
            }
        }
        if (bestDigit < 0) return "0";
        int p = pos[bestDigit][0] + 1;
        targets(after, bestDigit, p, need);
        string out(1, char('0' + bestDigit));
        int remaining = bestLen - 1;
        while (remaining > 0) {
            for (int d = 9; d >= 0; d--) {
                if (need[d] == 0) continue;
                auto it = lower_bound(pos[d].begin(), pos[d].end(), p);
                if (it == pos[d].end()) continue;
                int q = *it;
                need[d]--;
                bool ok = true;
                for (int e = 0; e < 10 && ok; e++)
                    if (need[e] > after[e][q + 1]) ok = false;
                if (ok) {
                    out += char('0' + d);
                    p = q + 1;
                    remaining--;
                    break;
                }
                need[d]++;
            }
        }
        return out;
    }
};
