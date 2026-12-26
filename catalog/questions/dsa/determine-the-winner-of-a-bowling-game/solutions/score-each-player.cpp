#include <vector>
using namespace std;

class Solution {
public:
    int isWinner(vector<int>& player1, vector<int>& player2) {
        int a = score(player1);
        int b = score(player2);
        if (a > b) {
            return 1;
        }
        if (b > a) {
            return 2;
        }
        return 0;
    }

private:
    int score(const vector<int>& pins) {
        int total = 0;
        for (int i = 0; i < (int)pins.size(); i++) {
            int x = pins[i];
            bool strikeRecent = (i >= 1 && pins[i - 1] == 10) || (i >= 2 && pins[i - 2] == 10);
            int turnScore = strikeRecent ? 2 * x : x;
            total += turnScore;
        }
        return total;
    }
};
