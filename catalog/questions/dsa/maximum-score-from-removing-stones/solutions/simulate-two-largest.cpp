#include <vector>
using namespace std;

class Solution {
public:
    int maximumScore(int a, int b, int c) {
        vector<int> piles = {a, b, c};
        int score = 0;
        while (true) {
            // The pile with the most stones left.
            int top = 0;
            for (int pile = 1; pile < 3; pile++) {
                if (piles[pile] > piles[top]) top = pile;
            }
            // The larger of the other two piles.
            int other = top == 0 ? 1 : 0;
            for (int pile = 0; pile < 3; pile++) {
                if (pile != top && piles[pile] > piles[other]) other = pile;
            }
            // Fewer than two piles still have stones.
            if (piles[other] <= 0) break;
            piles[top]--;
            piles[other]--;
            score++;
        }
        return score;
    }
};
