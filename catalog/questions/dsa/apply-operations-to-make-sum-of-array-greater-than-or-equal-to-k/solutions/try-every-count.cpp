#include <algorithm>
using namespace std;

class Solution {
public:
    int minOperations(int k) {
        int best = k - 1;  // one element raised to k, with no copies
        for (int count = 1; count <= k; count++) {
            int value = (k + count - 1) / count;  // rounded up, so count times value reaches k
            int adds = value - 1;
            int copies = count - 1;
            int cost = adds + copies;
            best = min(best, cost);
        }
        return best;
    }
};
