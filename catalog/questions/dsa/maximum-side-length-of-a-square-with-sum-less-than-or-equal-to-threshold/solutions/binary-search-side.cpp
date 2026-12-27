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
                long long up = prefix[i][j + 1], back = prefix[i + 1][j], both = prefix[i][j];
                long long stored = mat[i][j] + up + back - both;
                prefix[i + 1][j + 1] = stored;
            }
        }
        auto fits = [&](int side) {
            for (int top = 0; top + side <= m; top++) {
                for (int left = 0; left + side <= n; left++) {
                    int bottom = top + side, right = left + side;
                    long long whole = prefix[bottom][right], above = prefix[top][right];
                    long long beside = prefix[bottom][left], corner = prefix[top][left];
                    long long total = whole - above - beside + corner;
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
