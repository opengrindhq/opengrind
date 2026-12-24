#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    bool isToeplitzMatrix(vector<vector<int>>& matrix) {
        // Column minus row is the same for every cell on one diagonal, so it names the diagonal.
        map<int, vector<int>> diagonals;
        for (int i = 0; i < (int)matrix.size(); i++) {
            for (int j = 0; j < (int)matrix[i].size(); j++) {
                diagonals[j - i].push_back(matrix[i][j]);
            }
        }
        for (auto& [d, values] : diagonals) {
            for (int a : values) {
                for (int b : values) {
                    if (a != b) {
                        return false;
                    }
                }
            }
        }
        return true;
    }
};
