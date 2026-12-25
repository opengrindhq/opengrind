#include <string>
using namespace std;

class Solution {
public:
    bool winnerOfGame(string colors) {
        string pieces = colors;
        int turn = 0; // 0 is Alice, 1 is Bob
        while (true) {
            char mine = turn == 0 ? 'A' : 'B';
            int found = -1;
            for (int i = 1; i + 1 < (int)pieces.size(); i++) {
                if (pieces[i - 1] == mine && pieces[i] == mine && pieces[i + 1] == mine) {
                    found = i;
                    break;
                }
            }
            // The player to move has no legal removal and loses.
            if (found < 0) return turn == 1;
            pieces.erase(found, 1);
            turn ^= 1;
        }
    }
};
