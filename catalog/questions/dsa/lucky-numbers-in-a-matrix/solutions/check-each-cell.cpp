#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> luckyNumbers(vector<vector<int>>& matrix) {
        int m = matrix.size(), n = matrix[0].size();
        vector<int> result;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int value = matrix[i][j];
                int smallest = value, largest = value;
                for (int k = 0; k < n; k++) smallest = min(smallest, matrix[i][k]);  // read the whole row
                for (int k = 0; k < m; k++) largest = max(largest, matrix[k][j]);    // read the whole column
                if (value == smallest && value == largest) result.push_back(value);
            }
        }
        return result;
    }
};
