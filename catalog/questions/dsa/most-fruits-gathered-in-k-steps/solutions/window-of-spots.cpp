#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTotalFruits(vector<vector<int>>& fruits, int startPos, int k) {
        int best = 0, total = 0, left = 0;
        for (int right = 0; right < (int)fruits.size(); right++) {
            int rightPos = fruits[right][0];
            total += fruits[right][1];
            while (left <= right) {
                int leftPos = fruits[left][0];
                // The cheapest walk goes to the nearer end of the run first, then across to the other end.
                int near = leftPos, far = rightPos;
                if (abs(startPos - rightPos) < abs(startPos - leftPos)) swap(near, far);
                int trip = abs(startPos - near);
                int gap = abs(far - near);
                int cost = trip + gap;
                if (cost <= k) break;
                // Too many steps: no longer run from this spot can fit either.
                total -= fruits[left][1];
                left++;
            }
            best = max(best, total);
        }
        return best;
    }
};
