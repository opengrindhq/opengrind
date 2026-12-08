#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTotalFruits(vector<vector<int>>& fruits, int startPos, int k) {
        int best = 0, total = 0, left = 0;
        for (int right = 0; right < (int)fruits.size(); right++) {
            total += fruits[right][1];
            int rightPos = fruits[right][0];
            // Covering the run from its left spot to its right spot costs the gap between them, plus the
            // shorter trip from the start to one of those two ends.
            while (left <= right &&
                   (rightPos - fruits[left][0]) +
                           min(abs(startPos - fruits[left][0]), abs(startPos - rightPos)) > k) {
                total -= fruits[left][1];
                left++;
            }
            best = max(best, total);
        }
        return best;
    }
};
