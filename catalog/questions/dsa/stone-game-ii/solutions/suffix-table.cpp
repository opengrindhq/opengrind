#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int stoneGameIi(vector<int>& piles) {
        int n = piles.size();
        vector<int> rest(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) rest[i] = rest[i + 1] + piles[i];
        vector<vector<int>> best(n + 1, vector<int>(n + 2, 0));
        for (int i = n - 1; i >= 0; i--) {
            for (int m = 1; m <= n; m++) {
                int top = 0;
                for (int x = 1; x <= min(2 * m, n - i); x++) {
                    top = max(top, rest[i] - best[i + x][max(m, x)]);
                }
                best[i][m] = top;
            }
        }
        return best[0][1];
    }
};
