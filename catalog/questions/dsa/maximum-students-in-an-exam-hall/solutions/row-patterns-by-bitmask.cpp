#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxStudents(vector<vector<char>>& seats) {
        int m = seats.size(), n = seats[0].size();
        int full = 1 << n;
        vector<int> good(m, 0);
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (seats[r][c] == '.') good[r] |= 1 << c;
            }
        }
        vector<int> patterns;
        for (int mask = 0; mask < full; mask++) {
            if ((mask & (mask >> 1)) == 0) patterns.push_back(mask);
        }
        vector<int> best(full, -1);
        best[0] = 0;
        for (int r = 0; r < m; r++) {
            vector<int> nxt(full, -1);
            for (int cur : patterns) {
                if (cur & ~good[r]) continue;
                int count = __builtin_popcount(cur);
                int blocked = (cur << 1) | (cur >> 1);
                for (int prev : patterns) {
                    if (best[prev] < 0 || (prev & blocked)) continue;
                    nxt[cur] = max(nxt[cur], best[prev] + count);
                }
            }
            best = nxt;
        }
        return *max_element(best.begin(), best.end());
    }
};
