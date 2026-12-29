#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minSmoke(vector<int>& colors) {
        int n = colors.size();
        // prefix[i]: the plain sum of the first i colors.
        vector<int> prefix(n + 1, 0);
        for (int p = 0; p < n; p++) prefix[p + 1] = prefix[p] + colors[p];
        // best[i][j]: the least smoke to merge potions i through j into one. A potion alone makes none.
        vector<vector<int>> best(n, vector<int>(n, 0));
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                int cheapest = INT_MAX;
                for (int k = i; k < j; k++) {
                    // The last merge comes after potion k. Each side is one potion by then.
                    int before = best[i][k];
                    int after = best[k + 1][j];
                    int left = (prefix[k + 1] - prefix[i]) % 100;
                    int right = (prefix[j + 1] - prefix[k + 1]) % 100;
                    int merge = left * right;
                    int total = before + after + merge;
                    cheapest = min(cheapest, total);
                }
                best[i][j] = cheapest;
            }
        }
        return best[0][n - 1];
    }
};
