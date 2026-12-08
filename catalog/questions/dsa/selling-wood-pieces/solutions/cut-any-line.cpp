#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long sellingWood(int m, int n, vector<vector<int>>& prices) {
        vector<vector<long long>> best(m + 1, vector<long long>(n + 1, 0));
        for (auto& p : prices) best[p[0]][p[1]] = p[2];
        for (int h = 1; h <= m; h++) {
            for (int w = 1; w <= n; w++) {
                long long value = best[h][w];
                // Cuts across the height, then across the width, using pieces that are already filled in.
                for (int i = 1; i <= h / 2; i++) value = max(value, best[i][w] + best[h - i][w]);
                for (int j = 1; j <= w / 2; j++) value = max(value, best[h][j] + best[h][w - j]);
                best[h][w] = value;
            }
        }
        return best[m][n];
    }
};
