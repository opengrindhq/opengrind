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
        for (int i = 0; i < n; i++) before[i + 1] = before[i] + nums[i];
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
            int ways = 0;
            long long s = total + delta;
            if (s % 2 == 0) ways += behind[s / 2];
            long long t = total - delta;
            if (t % 2 == 0) ways += ahead[t / 2];
            best = max(best, ways);
        }
        return best;
    }
};
