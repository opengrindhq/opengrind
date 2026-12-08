#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostToLevel(vector<int>& nums, int cost1, int cost2) {
        long long n = nums.size();
        long long low = *min_element(nums.begin(), nums.end());
        long long high = *max_element(nums.begin(), nums.end());
        long long total = 0;
        for (int v : nums) total += v;
        auto cost = [&](long long target) {
            long long need = n * target - total;
            long long biggest = target - low;
            if (cost2 >= 2LL * cost1) return need * cost1;
            long long pairs = min(need / 2, need - biggest);
            return need * cost1 - pairs * (2LL * cost1 - cost2);
        };
        vector<long long> targets = {high, high + 1, high + 2};
        if (n >= 3) {
            long long boundary = max(high, ceilDiv(total - 2 * low, n - 2));
            for (long long t = boundary - 1; t <= boundary + 2; t++) targets.push_back(t);
        }
        long long best = LLONG_MAX;
        for (long long t : targets) {
            if (t >= high) best = min(best, cost(t));
        }
        return (int)(best % 1000000007LL);
    }

private:
    static long long ceilDiv(long long a, long long b) {
        return a >= 0 ? (a + b - 1) / b : a / b;
    }
};
