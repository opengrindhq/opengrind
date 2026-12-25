#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int orderOfLargestPlusSign(int n, vector<vector<int>>& mines) {
        vector<vector<int>> grid(n, vector<int>(n, 1));
        for (auto& mine : mines) {
            grid[mine[0]][mine[1]] = 0;
        }
        // order[r][c]: the order of the largest plus sign centred there.
        vector<vector<int>> order(n, vector<int>(n, 0));
        int best = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                int k = 0;
                // Ring k: the four cells k steps away from the centre, which must all hold ones.
                while (r - k >= 0 && r + k < n && c - k >= 0 && c + k < n
                       && grid[r - k][c] && grid[r + k][c] && grid[r][c - k] && grid[r][c + k]) {
                    k++;
                }
                order[r][c] = k;
                best = max(best, k);
            }
        }
        return best;
    }
};
