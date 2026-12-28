using namespace std;

class Solution {
public:
    bool winnerOfCandies(int x, int y) {
        int holds[2] = {x, y};
        int player = 0;
        int move = 1;
        while (holds[player] >= move) {
            int left = holds[player] - move;
            holds[player] = left;
            holds[1 - player] += move;
            player = 1 - player;
            move += 1;
        }
        // The player who could not give the required amount loses.
        return player == 1;
    }
};
