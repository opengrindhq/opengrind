#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequency(vector<int>& nums, int k, int numOperations) {
        vector<long long> values(nums.begin(), nums.end());
        sort(values.begin(), values.end());

        set<long long> targets;
        for (long long v : values) {
            targets.insert(v - k);
            targets.insert(v);
            targets.insert(v + k);
        }

        int best = 0;
        for (long long target : targets) {
            int same = static_cast<int>(upper_bound(values.begin(), values.end(), target) -
                                        lower_bound(values.begin(), values.end(), target));
            int reachable = static_cast<int>(upper_bound(values.begin(), values.end(), target + k) -
                                             lower_bound(values.begin(), values.end(), target - k));
            best = max(best, same + min(numOperations, reachable - same));
        }
        return best;
    }
};
