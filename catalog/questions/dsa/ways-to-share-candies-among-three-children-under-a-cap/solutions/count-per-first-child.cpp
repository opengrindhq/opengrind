#include <algorithm>
using namespace std;

class Solution {
public:
    int distributeCandies(int n, int limit) {
        int count = 0;
        for (int first = 0; first <= min(n, limit); first++) {
            int rest = n - first;
            int low = max(0, rest - limit);  // the second child needs at least this much so the third is within the limit
            int high = min(rest, limit);
            if (high >= low) {
                int ways = high - low + 1;
                count += ways;
            }
        }
        return count;
    }
};
