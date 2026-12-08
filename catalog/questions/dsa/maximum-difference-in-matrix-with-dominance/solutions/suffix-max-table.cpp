#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDifference(vector<vector<int>>& mat) {
        int n = mat.size();
        const int NEG = -1000000000;
        vector<vector<int>> best(n + 1, vector<int>(n + 1, NEG));
        for (int i = n - 1; i >= 0; i--)
            for (int j = n - 1; j >= 0; j--)
                best[i][j] = max(mat[i][j], max(best[i + 1][j], best[i][j + 1]));
        int ans = NEG;
        for (int c = 0; c < n - 1; c++)
            for (int d = 0; d < n - 1; d++)
                ans = max(ans, best[c + 1][d + 1] - mat[c][d]);
        return ans;
    }
};
