#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maximumBobPoints(int numArrows, vector<int>& aliceArrows) {
        int bestPoints = -1, bestMask = 0;
        for (int mask = 0; mask < (1 << 12); mask++) {
            int arrows = 0, points = 0;
            for (int s = 0; s < 12; s++) {
                if ((mask >> s) & 1) {
                    // Winning a target takes one more arrow than Alice put there.
                    arrows += aliceArrows[s] + 1;
                    points += s;
                }
            }
            if (arrows <= numArrows && points > bestPoints) {
                bestPoints = points;
                bestMask = mask;
            }
        }
        vector<int> bob(12, 0);
        int used = 0;
        for (int s = 0; s < 12; s++) {
            if ((bestMask >> s) & 1) {
                bob[s] = aliceArrows[s] + 1;
                used += bob[s];
            }
        }
        // Spare arrows go to target 0, which is worth no points.
        bob[0] += numArrows - used;
        return bob;
    }
};
