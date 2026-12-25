#include <vector>

using namespace std;

class Solution {
public:
    int maxCount(int m, int n, vector<vector<int>>& ops) {
        vector<vector<int>> grid(m, vector<int>(n, 0));
        for (const auto& op : ops) {
            int a = op[0], b = op[1];
            for (int r = 0; r < a; r++) {
                for (int c = 0; c < b; c++) {
                    grid[r][c] += 1;
                }
            }
        }
        int most = 0;
        int count = 0;
        for (const auto& row : grid) {
            for (int value : row) {
                if (value > most) {
                    most = value;
                    count = 0;
                }
                if (value == most) {
                    count += 1;
                }
            }
        }
        return count;
    }
};
