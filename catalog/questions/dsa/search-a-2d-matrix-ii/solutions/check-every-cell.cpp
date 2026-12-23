#include <vector>
using namespace std;

class Solution {
public:
    bool searchMatrix(vector<vector<int>>& matrix, int target) {
        for (int row = 0; row < (int)matrix.size(); row++) {
            for (int col = 0; col < (int)matrix[row].size(); col++) {
                int value = matrix[row][col];
                if (value == target) return true;
            }
        }
        return false;
    }
};
