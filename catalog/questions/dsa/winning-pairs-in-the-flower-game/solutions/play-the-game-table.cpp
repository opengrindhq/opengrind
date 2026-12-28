#include <vector>
using namespace std;

class Solution {
public:
    long long flowerGame(int n, int m) {
        // win[x][y]: the player about to move wins with x flowers on one side and y on the other.
        vector<vector<bool>> win(n + 1, vector<bool>(m + 1, false));
        long long count = 0;
        for (int x = 0; x <= n; x++) {
            for (int y = 0; y <= m; y++) {
                int total = x + y;  // flowers left
                bool wins = false;  // none left: the other player has just taken the last one
                if (total > 0) {
                    // One flower goes, from either side. The move is good if the other player then loses.
                    wins = (x > 0 && !win[x - 1][y]) || (y > 0 && !win[x][y - 1]);
                }
                win[x][y] = wins;
                if (x >= 1 && y >= 1 && wins) count++;
            }
        }
        return count;
    }
};
