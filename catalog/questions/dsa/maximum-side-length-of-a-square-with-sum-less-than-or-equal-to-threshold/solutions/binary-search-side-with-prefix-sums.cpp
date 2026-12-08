#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSideLength(vector<vector<int>>& mat, int threshold) {
        int m = mat.size(), n = mat[0].size();
        vector<vector<long long>> prefix(m + 1, vector<long long>(n + 1, 0));
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                prefix[i + 1][j + 1] = mat[i][j] + prefix[i][j + 1] + prefix[i + 1][j] - prefix[i][j];
            }
        }
        auto fits = [&](int side) {
            for (int top = 0; top + side <= m; top++) {
                for (int left = 0; left + side <= n; left++) {
                    int bottom = top + side, right = left + side;
                    long long total = prefix[bottom][right] - prefix[top][right] - prefix[bottom][left] + prefix[top][left];
                    if (total <= threshold) return true;
                }
            }
            return false;
        };
        int low = 0, high = min(m, n);
        while (low < high) {
            int mid = (low + high + 1) / 2;
            if (fits(mid)) {
                low = mid;
            } else {
                high = mid - 1;
            }
        }
        return low;
    }
};
