#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequency(vector<int>& nums, int k, int numOperations) {
        vector<long long> values(nums.begin(), nums.end());
        sort(values.begin(), values.end());

        // Each number, and the lowest and highest value it can be moved to.
        set<long long> targets;
        for (long long v : values) {
            targets.insert(v - k);
            targets.insert(v);
            targets.insert(v + k);
        }

        int best = 0;
        for (long long target : targets) {
            long long low = target - k, high = target + k;
            // Where the values in reach begin, and just after the last of them.
            int first = static_cast<int>(lower_bound(values.begin(), values.end(), low) - values.begin());
            int past = static_cast<int>(upper_bound(values.begin(), values.end(), high) - values.begin());
            int reachable = past - first;
            int same = static_cast<int>(upper_bound(values.begin(), values.end(), target) -
                                        lower_bound(values.begin(), values.end(), target));
            int moved = min(numOperations, reachable - same);
            int total = same + moved;
            best = max(best, total);
        }
        return best;
    }
};
