#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxGold(vector<vector<int>>& mine) {
        int n = mine.size(), m = mine[0].size();
        vector<int> best(n);
        for (int r = 0; r < n; r++) best[r] = mine[r][0];
        for (int c = 1; c < m; c++) {
            vector<int> next(n);
            for (int r = 0; r < n; r++) {
                int prev = best[r];
                if (r > 0) prev = max(prev, best[r - 1]);
                if (r + 1 < n) prev = max(prev, best[r + 1]);
                next[r] = prev + mine[r][c];
            }
            best = next;
        }
        return *max_element(best.begin(), best.end());
    }
};
