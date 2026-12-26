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
            vector<int> before = best;
            for (int r = 0; r < n; r++) {
                int up = r - 1, down = r + 1;
                int largest = before[r];
                if (up >= 0) largest = max(largest, before[up]);
                if (down < n) largest = max(largest, before[down]);
                best[r] = largest + mine[r][c];
            }
        }
        return *max_element(best.begin(), best.end());
    }
};
