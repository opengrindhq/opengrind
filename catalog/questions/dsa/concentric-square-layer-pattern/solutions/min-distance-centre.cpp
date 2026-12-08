#include <cstdlib>
#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> magicalPattern(int n) {
        int size = 2 * n - 1, c = n - 1;
        vector<vector<int>> grid(size, vector<int>(size));
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                grid[i][j] = min(abs(i - c), abs(j - c)) + 1;
        return grid;
    }
};
