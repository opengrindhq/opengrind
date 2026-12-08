#include <algorithm>
using namespace std;

class Solution {
public:
    int leastOpsExpressTarget(int x, int target) {
        // pos: cheapest cost when the running total ends at or above the digits so far; neg: cheapest when below.
        int pos = 0, neg = 0, k = 0;
        while (target > 0) {
            int cur = target % x;
            target /= x;
            if (k > 0) {
                int nextPos = min(cur * k + pos, (cur + 1) * k + neg);
                int nextNeg = min((x - cur) * k + pos, (x - cur - 1) * k + neg);
                pos = nextPos;
                neg = nextNeg;
            } else {
                pos = cur * 2;
                neg = (x - cur) * 2;
            }
            k++;
        }
        return min(pos, k + neg) - 1;
    }
};
