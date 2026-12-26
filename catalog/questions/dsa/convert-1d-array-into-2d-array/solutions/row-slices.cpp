#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> construct2DArray(vector<int>& original, int m, int n) {
        if ((long long)original.size() != (long long)m * n) {
            return {};
        }
        vector<vector<int>> grid(m, vector<int>(n));
        for (int i = 0; i < m; i++) {
            int start = i * n;
            int end = start + n;
            for (int k = start; k < end; k++) {
                grid[i][k - start] = original[k];
            }
        }
        return grid;
    }
};
