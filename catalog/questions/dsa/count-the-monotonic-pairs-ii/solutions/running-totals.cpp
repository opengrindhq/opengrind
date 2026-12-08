#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countOfPairs(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        // ways[v] counts the arrays so far whose first array is v at the current position.
        vector<long long> ways(nums[0] + 1, 1);
        for (size_t i = 1; i < nums.size(); i++) {
            // The second array can only fall, so the first array rises by at least the rise in nums.
            long long step = max(0, nums[i] - nums[i - 1]);
            vector<long long> totals(ways.size());
            long long running = 0;
            for (size_t v = 0; v < ways.size(); v++) {
                running = (running + ways[v]) % MOD;
                totals[v] = running;
            }
            vector<long long> next(nums[i] + 1, 0);
            for (long long w = 0; w <= nums[i]; w++) {
                long long top = min((long long)ways.size() - 1, w - step);
                if (top >= 0) next[w] = totals[top];
            }
            ways = next;
        }
        long long answer = 0;
        for (long long count : ways) answer = (answer + count) % MOD;
        return (int)answer;
    }
};
