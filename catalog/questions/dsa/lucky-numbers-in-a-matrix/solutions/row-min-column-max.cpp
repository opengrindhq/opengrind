#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> luckyNumbers(vector<vector<int>>& matrix) {
        int m = matrix.size(), n = matrix[0].size();
        vector<int> rowMin(m), colMax(n, 0);
        for (int i = 0; i < m; i++) {
            rowMin[i] = *min_element(matrix[i].begin(), matrix[i].end());
        }
        for (int j = 0; j < n; j++) {
            for (int i = 0; i < m; i++) colMax[j] = max(colMax[j], matrix[i][j]);
        }
        vector<int> result;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (matrix[i][j] == rowMin[i] && matrix[i][j] == colMax[j]) result.push_back(matrix[i][j]);
            }
        }
        return result;
    }
};
