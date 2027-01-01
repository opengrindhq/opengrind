#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> modifiedMatrix(vector<vector<int>>& matrix) {
        int m = matrix.size(), n = matrix[0].size();
        vector<vector<int>> answer = matrix;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (matrix[i][j] == -1) {
                    // Read the whole column to find its largest value.
                    int largest = -1;
                    for (int r = 0; r < m; r++) {
                        largest = max(largest, matrix[r][j]);
                    }
                    answer[i][j] = largest;
                }
            }
        }
        return answer;
    }
};
