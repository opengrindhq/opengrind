#include <algorithm>
#include <cstdlib>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequency(vector<int>& nums, int k, int numOperations) {
        // Each number, and the lowest and highest value it can be moved to.
        set<long long> targets;
        for (long long v : nums) {
            targets.insert(v - k);
            targets.insert(v);
            targets.insert(v + k);
        }

        int best = 0;
        for (long long target : targets) {
            int same = 0, reachable = 0;
            for (long long v : nums) {
                long long gap = llabs(v - target);
                if (gap == 0) same++;
                if (gap <= k) reachable++;
            }
            int moved = min(numOperations, reachable - same);
            int total = same + moved;
            best = max(best, total);
        }
        return best;
    }
};
