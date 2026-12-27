#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int mergeStones(vector<int>& stones, int k) {
        int n = stones.size();
        if ((n - 1) % (k - 1)) return -1;
        vector<int> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stones[i];
        // best[i][j]: the least cost to merge piles i to j as far as they go: to one pile, or to fewer than k.
        vector<vector<int>> best(n, vector<int>(n, 0));
        for (int length = 2; length <= n; length++) {
            int pilesLeft = (length - 1) % (k - 1) + 1;
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                int cheapest = INT_MAX;
                // The left part ends as one pile, the right part is merged on its own.
                for (int m = i; m < j; m += k - 1) {
                    int split = best[i][m] + best[m + 1][j];
                    cheapest = min(cheapest, split);
                }
                int cost = cheapest;
                if (pilesLeft == 1) {  // a last move joins the final k piles, and pays for every stone
                    int total = prefix[j + 1] - prefix[i];
                    cost += total;
                }
                best[i][j] = cost;
            }
        }
        return best[0][n - 1];
    }
};
