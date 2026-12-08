#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int winningPlayerCount(int n, vector<vector<int>>& pick) {
        vector<vector<int>> counts(n, vector<int>(11, 0));
        for (auto& p : pick) {
            counts[p[0]][p[1]]++;
        }
        int winners = 0;
        for (int i = 0; i < n; i++) {
            int best = 0;
            for (int color = 0; color <= 10; color++) {
                best = max(best, counts[i][color]);
            }
            // A player wins when they hold more balls of one color than their own number.
            if (best > i) {
                winners++;
            }
        }
        return winners;
    }
};
