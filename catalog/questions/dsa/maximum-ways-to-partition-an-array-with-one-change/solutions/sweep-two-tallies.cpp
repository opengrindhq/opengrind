#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int waysToPartition(vector<int>& nums, int k) {
        int n = nums.size();
        long long total = 0;
        for (int x : nums) total += x;
        // before[p] is the sum of the first p elements.
        vector<long long> before(n + 1, 0);
        for (int j = 0; j < n; j++) before[j + 1] = before[j] + nums[j];
        unordered_map<long long, int> ahead, behind;
        for (int p = 1; p < n; p++) ahead[before[p]]++;
        int best = 0;
        for (int p = 1; p < n; p++) {
            if (2 * before[p] == total) best++;
        }
        for (int i = 0; i < n; i++) {
            if (i > 0) {
                ahead[before[i]]--;
                behind[before[i]]++;
            }
            long long delta = k - nums[i];
            long long newTotal = total + delta;
            int foundBehind = 0;
            int foundAhead = 0;
            // Split points before element i keep their sums, so they need half of the new total as it is.
            if (newTotal % 2 == 0) {
                long long needBehind = newTotal / 2;
                foundBehind = behind[needBehind];
            }
            // Split points after element i will move by delta. before + delta = (total + delta) / 2 gives this need.
            if ((total - delta) % 2 == 0) {
                long long needAhead = (total - delta) / 2;
                foundAhead = ahead[needAhead];
            }
            int ways = foundBehind + foundAhead;
            best = max(best, ways);
        }
        return best;
    }
};
