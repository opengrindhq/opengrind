#include <vector>

using namespace std;

class Solution {
public:
    vector<int> findPeakGrid(vector<vector<int>>& mat) {
        int m = mat.size();
        int n = mat[0].size();
        int low = 0;
        int high = n - 1;
        while (low <= high) {
            int mid = low + (high - low) / 2;
            int bestRow = 0;
            for (int r = 1; r < m; r++) {
                if (mat[r][mid] > mat[bestRow][mid]) {
                    bestRow = r;
                }
            }
            int val = mat[bestRow][mid];
            int left = (mid > 0) ? mat[bestRow][mid - 1] : -1;
            int right = (mid + 1 < n) ? mat[bestRow][mid + 1] : -1;
            if (val > left && val > right) {
                return {bestRow, mid};
            }
            if (left > val) {
                high = mid - 1;
            } else {
                low = mid + 1;
            }
        }
        return {0, 0};
    }
};
