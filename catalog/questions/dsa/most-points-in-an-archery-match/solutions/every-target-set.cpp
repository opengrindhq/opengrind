#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maximumBobPoints(int numArrows, vector<int>& aliceArrows) {
        int bestPoints = -1, bestMask = 0;
        for (int mask = 0; mask < (1 << 12); mask++) {
            int arrows = 0, points = 0;
            for (int target = 0; target < 12; target++) {
                if ((mask >> target) & 1) {
                    // Winning a target takes one more arrow than Alice put there.
                    arrows += aliceArrows[target] + 1;
                    points += target;
                }
            }
            if (arrows <= numArrows && points > bestPoints) {
                bestPoints = points;
                bestMask = mask;
            }
        }
        vector<int> bob(12, 0);
        int used = 0;
        for (int target = 0; target < 12; target++) {
            if ((bestMask >> target) & 1) {
                bob[target] = aliceArrows[target] + 1;
                used += bob[target];
            }
        }
        // Spare arrows go to target 0, which is worth no points.
        bob[0] += numArrows - used;
        return bob;
    }
};
