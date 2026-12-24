#include <vector>
using namespace std;

class Solution {
public:
    bool isToeplitzMatrix(vector<vector<int>>& matrix) {
        // The top row and the left column have no cell before them on their diagonal, so start at 1.
        for (size_t i = 1; i < matrix.size(); i++) {
            for (size_t j = 1; j < matrix[i].size(); j++) {
                int before = matrix[i - 1][j - 1];
                int value = matrix[i][j];
                if (value != before) {
                    return false;
                }
            }
        }
        return true;
    }
};
