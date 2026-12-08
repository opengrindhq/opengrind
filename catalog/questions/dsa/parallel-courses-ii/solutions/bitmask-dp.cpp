#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minNumberOfSemesters(int n, vector<vector<int>>& relations, int k) {
        vector<int> need(n, 0);
        for (auto& r : relations) need[r[1] - 1] |= 1 << (r[0] - 1);
        int full = (1 << n) - 1;
        int unreached = n + 1;
        vector<int> best(1 << n, unreached);
        best[0] = 0;
        for (int done = 0; done < (1 << n); done++) {
            if (best[done] == unreached) continue;
            int open = 0;
            for (int c = 0; c < n; c++) {
                if (!((done >> c) & 1) && (need[c] & done) == need[c]) open |= 1 << c;
            }
            int take = min(k, __builtin_popcount(open));
            for (int pick = open; pick > 0; pick = (pick - 1) & open) {
                if (__builtin_popcount(pick) != take) continue;
                int after = done | pick;
                best[after] = min(best[after], best[done] + 1);
            }
        }
        return best[full];
    }
};
