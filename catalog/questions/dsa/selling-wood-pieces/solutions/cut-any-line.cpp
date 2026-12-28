#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long sellingWood(int m, int n, vector<vector<int>>& prices) {
        // best[h][w]: the most money from a piece h tall and w wide. It starts as the price of selling it whole.
        vector<vector<long long>> best(m + 1, vector<long long>(n + 1, 0));
        for (auto& p : prices) best[p[0]][p[1]] = p[2];
        for (int h = 1; h <= m; h++) {
            for (int w = 1; w <= n; w++) {
                long long whole = best[h][w];
                long long value = whole;
                // Cut across, after i units of height. Both pieces are shorter, so their values are ready.
                for (int i = 1; i <= h / 2; i++) {
                    long long top = best[i][w], bottom = best[h - i][w];
                    long long across = top + bottom;
                    value = max(value, across);
                }
                // Cut down, after j units of width. Both pieces are narrower.
                for (int j = 1; j <= w / 2; j++) {
                    long long left = best[h][j], right = best[h][w - j];
                    long long down = left + right;
                    value = max(value, down);
                }
                best[h][w] = value;
            }
        }
        return best[m][n];
    }
};
