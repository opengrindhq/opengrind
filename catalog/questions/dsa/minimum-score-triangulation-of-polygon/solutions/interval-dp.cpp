#include <climits>
#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minScoreTriangulation(vector<int>& values) {
        int n = values.size();
        vector<vector<int>> best(n, vector<int>(n, 0));
        for (int length = 2; length < n; length++) {
            for (int i = 0; i + length < n; i++) {
                int j = i + length;
                int cheapest = INT_MAX;
                for (int k = i + 1; k < j; k++) {
                    cheapest = min(cheapest, best[i][k] + best[k][j] + values[i] * values[k] * values[j]);
                }
                best[i][j] = cheapest;
            }
        }
        return best[0][n - 1];
    }
};
