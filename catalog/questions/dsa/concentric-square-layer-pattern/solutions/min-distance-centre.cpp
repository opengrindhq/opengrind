#include <cstdlib>
#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> magicalPattern(int n) {
        int size = 2 * n - 1, mid = n - 1;
        vector<vector<int>> grid(size, vector<int>(size));
        for (int i = 0; i < size; i++) {
            int rowDist = abs(i - mid);
            for (int j = 0; j < size; j++) {
                int colDist = abs(j - mid);
                grid[i][j] = min(rowDist, colDist) + 1;
            }
        }
        return grid;
    }
};
