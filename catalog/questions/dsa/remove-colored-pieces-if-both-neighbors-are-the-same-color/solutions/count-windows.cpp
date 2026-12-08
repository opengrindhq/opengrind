#include <string>
using namespace std;

class Solution {
public:
    bool winnerOfGame(string colors) {
        int aliceMoves = 0, bobMoves = 0;
        for (size_t i = 1; i + 1 < colors.size(); i++) {
            char left = colors[i - 1], mid = colors[i], right = colors[i + 1];
            if (left == 'A' && mid == 'A' && right == 'A') aliceMoves++;
            else if (left == 'B' && mid == 'B' && right == 'B') bobMoves++;
        }
        return aliceMoves > bobMoves;
    }
};
