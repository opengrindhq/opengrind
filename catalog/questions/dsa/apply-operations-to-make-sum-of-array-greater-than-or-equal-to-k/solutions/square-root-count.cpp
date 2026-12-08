#include <algorithm>
using namespace std;

class Solution {
public:
    int minOperations(int k) {
        int best = k - 1;  // one element raised to k, with no copies
        int limit = 1;
        while (limit * limit <= k) {
            limit++;
        }
        for (int copies = 1; copies <= limit; copies++) {
            int value = (k + copies - 1) / copies;  // rounded up, so copies times value reaches k
            best = min(best, copies + value - 2);
        }
        return best;
    }
};
