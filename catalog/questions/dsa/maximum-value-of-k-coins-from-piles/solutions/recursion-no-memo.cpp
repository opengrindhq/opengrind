#include <vector>
#include <algorithm>
using namespace std;

class Solution {
    // Best total from piles i onward, taking at most `left` coins.
    int bestFrom(vector<vector<int>>& piles, int i, int left) {
        if (left == 0) {
            return 0;
        }
        int fits = min((int)piles[i].size(), left); // the most coins this pile can give
        int best = 0;
        int total = 0; // value of this pile's top t coins
        for (int t = 0; t <= fits; t++) {
            if (t > 0) {
                total += piles[i][t - 1];
            }
            int after = i + 1 < (int)piles.size() ? bestFrom(piles, i + 1, left - t) : 0;
            best = max(best, total + after);
        }
        return best;
    }

public:
    int maxValueOfCoins(vector<vector<int>>& piles, int k) {
        int result = bestFrom(piles, 0, k);
        return result;
    }
};
