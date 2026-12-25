#include <string>
using namespace std;

class Solution {
public:
    bool winnerOfGame(string colors) {
        int aliceMoves = 0, bobMoves = 0;
        int n = colors.size();
        for (int mid = 1; mid + 1 < n; mid++) {
            int left = mid - 1, right = mid + 1;
            string triple = colors.substr(left, right - left + 1);
            if (triple == "AAA") aliceMoves++;
            else if (triple == "BBB") bobMoves++;
        }
        // Each removal takes one move from its owner and gives none to the other, so the winner is decided here.
        return aliceMoves > bobMoves;
    }
};
