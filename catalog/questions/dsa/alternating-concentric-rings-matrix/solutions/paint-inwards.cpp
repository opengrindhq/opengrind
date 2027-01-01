#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<char>> alternatingRings(int n, int m) {
        vector<vector<char>> grid(n, vector<char>(m));
        for (int ring = 0; ring < (min(n, m) + 1) / 2; ring++) {
            int bottom = n - 1 - ring;
            int right = m - 1 - ring;
            char ch = ring % 2 == 0 ? 'X' : '0';
            for (int i = ring; i <= bottom; i++) {
                for (int j = ring; j <= right; j++) {
                    grid[i][j] = ch;
                }
            }
        }
        return grid;
    }
};
