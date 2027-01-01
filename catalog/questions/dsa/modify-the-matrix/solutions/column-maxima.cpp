#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> modifiedMatrix(vector<vector<int>>& matrix) {
        int m = matrix.size(), n = matrix[0].size();
        // First pass: the largest value in each column. No cell is below -1.
        vector<int> colMax(n, -1);
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                colMax[j] = max(colMax[j], matrix[i][j]);
            }
        }
        // Second pass: each -1 takes its column's largest value.
        vector<vector<int>> answer = matrix;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int value = matrix[i][j];
                if (value == -1) {
                    answer[i][j] = colMax[j];
                }
            }
        }
        return answer;
    }
};
