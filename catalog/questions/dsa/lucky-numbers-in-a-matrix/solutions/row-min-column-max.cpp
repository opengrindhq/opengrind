#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> luckyNumbers(vector<vector<int>>& matrix) {
        int m = matrix.size(), n = matrix[0].size();
        // One number for each row: its smallest value.
        vector<int> rowMin;
        for (int i = 0; i < m; i++) {
            int smallest = matrix[i][0];
            for (int j = 1; j < n; j++) smallest = min(smallest, matrix[i][j]);
            rowMin.push_back(smallest);
        }
        // One number for each column: its largest value.
        vector<int> colMax;
        for (int j = 0; j < n; j++) {
            int largest = matrix[0][j];
            for (int i = 1; i < m; i++) largest = max(largest, matrix[i][j]);
            colMax.push_back(largest);
        }
        // A cell is lucky when it is both of its two numbers.
        vector<int> result;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int value = matrix[i][j];
                if (value == rowMin[i] && value == colMax[j]) result.push_back(value);
            }
        }
        return result;
    }
};
