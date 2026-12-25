#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int stoneGameIi(vector<int>& piles) {
        return play(piles, 0, 1);
    }

private:
    // The most stones the player to move gets from pile i onward, with no memory of earlier turns.
    int play(const vector<int>& piles, int i, int m) {
        int n = piles.size();
        if (i >= n) return 0;
        int rest = 0;
        for (int j = i; j < n; j++) rest += piles[j];
        int top = 0;
        for (int x = 1; x <= min(2 * m, n - i); x++) {
            int theirs = play(piles, i + x, max(m, x)); // what the other player then gets
            int mine = rest - theirs;
            top = max(top, mine);
        }
        return top;
    }
};
