#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int stoneGameVii(vector<int>& stones) {
        int total = accumulate(stones.begin(), stones.end(), 0);
        return best(stones, 0, (int)stones.size() - 1, total);
    }

private:
    // The best gap for the player to move on stones[left..right], which add up to total.
    int best(const vector<int>& stones, int left, int right, int total) {
        if (left == right) return 0;
        // A turn scores what is left after it. Then the other player moves first on that.
        int scoreLeft = total - stones[left];
        int afterLeft = best(stones, left + 1, right, scoreLeft);
        int takeLeft = scoreLeft - afterLeft;
        int scoreRight = total - stones[right];
        int afterRight = best(stones, left, right - 1, scoreRight);
        int takeRight = scoreRight - afterRight;
        int gap = max(takeLeft, takeRight);
        return gap;
    }
};
