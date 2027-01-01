#include <vector>
using namespace std;

class Solution {
public:
    int coinToFlip(vector<vector<int>>& board, int secret) {
        int value = 0;
        for (int r = 0; r < 8; r++)
            for (int c = 0; c < 8; c++)
                if (board[r][c]) {
                    int number = r * 8 + c;
                    value ^= number;
                }
        int gap = value ^ secret;
        return gap ? gap : -1;
    }
};
