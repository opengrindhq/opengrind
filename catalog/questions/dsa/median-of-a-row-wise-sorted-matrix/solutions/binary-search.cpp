#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int matrixMedian(vector<vector<int>>& matrix) {
        int rows = matrix.size(), cols = matrix[0].size();
        long long need = ((long long)rows * cols + 1) / 2;
        int low = matrix[0][0], high = matrix[0][cols - 1];
        for (auto& row : matrix) {
            low = min(low, row.front());
            high = max(high, row.back());
        }
        while (low < high) {
            int mid = low + (high - low) / 2;
            long long count = 0;
            for (auto& row : matrix)
                count += upper_bound(row.begin(), row.end(), mid) - row.begin();
            if (count >= need) high = mid;
            else low = mid + 1;
        }
        return low;
    }
};
