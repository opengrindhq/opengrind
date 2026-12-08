#include <vector>
using namespace std;

class Solution {
public:
    bool canMakeSquare(vector<vector<char>>& grid) {
        for (int top = 0; top < 2; top++) {
            for (int left = 0; left < 2; left++) {
                int blacks = 0;
                for (int r = top; r <= top + 1; r++) {
                    for (int c = left; c <= left + 1; c++) {
                        if (grid[r][c] == 'B') blacks++;
                    }
                }
                if (blacks != 2) return true;
            }
        }
        return false;
    }
};
