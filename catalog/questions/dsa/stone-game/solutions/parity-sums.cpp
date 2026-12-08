#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool stoneGame(vector<int>& piles) {
        long long total = 0, evenPositions = 0;
        for (int i = 0; i < (int)piles.size(); i++) {
            total += piles[i];
            if (i % 2 == 0) {
                evenPositions += piles[i];
            }
        }
        return 2 * max(evenPositions, total - evenPositions) > total;
    }
};
