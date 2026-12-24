#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool stoneGame(vector<int>& piles) {
        int n = piles.size();
        // best[i][j]: the most the player to move can finish ahead by on the stretch piles[i..j].
        vector<vector<int>> best(n, vector<int>(n, 0));
        for (int i = 0; i < n; i++) {
            best[i][i] = piles[i];
        }
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length <= n; i++) {
                int j = i + length - 1;
                // After a take, the other player moves next, and their lead on the rest counts against this one.
                int afterLeft = best[i + 1][j];
                int afterRight = best[i][j - 1];
                int takeLeft = piles[i] - afterLeft;
                int takeRight = piles[j] - afterRight;
                best[i][j] = max(takeLeft, takeRight);
            }
        }
        return best[0][n - 1] > 0;
    }
};
