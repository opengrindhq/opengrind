#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countOfPairs(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        vector<long long> ways(nums[0] + 1, 1);
        for (size_t i = 1; i < nums.size(); i++) {
            int rise = max(0, nums[i] - nums[i - 1]);
            vector<long long> running(ways.size());
            long long total = 0;
            for (size_t u = 0; u < ways.size(); u++) {
                total = (total + ways[u]) % MOD;
                running[u] = total;
            }
            int last = (int)ways.size() - 1;
            vector<long long> next(nums[i] + 1, 0);
            for (int v = 0; v <= nums[i]; v++) {
                int u = min(v - rise, last);
                next[v] = u >= 0 ? running[u] : 0;
            }
            ways = next;
        }
        long long sum = 0;
        for (long long w : ways) sum = (sum + w) % MOD;
        return (int)sum;
    }
};
