#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int commonElement(vector<vector<int>>& matrix) {
        for (int c = 0; c < (int)matrix[0].size(); c++) {
            int value = matrix[0][c];
            bool inEvery = true;
            for (int r = 1; r < (int)matrix.size(); r++) {
                bool found = find(matrix[r].begin(), matrix[r].end(), value) != matrix[r].end();
                if (!found) {
                    inEvery = false;
                    break;
                }
            }
            if (inEvery) return value;
        }
        return -1;
    }
};
