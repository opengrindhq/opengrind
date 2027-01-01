#include <vector>
using namespace std;

class Solution {
public:
    int coinToFlip(vector<vector<int>>& board, int secret) {
        for (int flip = -1; flip < 64; flip++) { // -1 flips nothing
            // The cells that show heads after this flip: the flipped coin shows its other side.
            vector<int> heads;
            for (int n = 0; n < 64; n++)
                if ((board[n / 8][n % 8] == 1) != (n == flip)) heads.push_back(n);
            int value = 0;
            for (int number : heads) value ^= number;
            if (value == secret) return flip;
        }
        return -1;
    }
};
