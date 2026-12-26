#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> buildPattern(int n) {
        int size = 2 * n - 1;
        vector<vector<int>> grid(size, vector<int>(size));
        for (int i = 0; i < size; i++) {
            for (int j = 0; j < size; j++) {
                int steps = min(min(i, j), min(size - 1 - i, size - 1 - j));
                grid[i][j] = n - steps;
            }
        }
        return grid;
    }
};
