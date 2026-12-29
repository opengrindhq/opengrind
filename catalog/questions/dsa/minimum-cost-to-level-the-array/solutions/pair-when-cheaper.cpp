#include <algorithm>
#include <climits>
#include <set>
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
        set<long long> levels = {high, high + 1, high + 2};
        if (n >= 3) {
            // the first level where the lowest value needs no more than all the others together
            long long boundary = max(high, (total - 2 * low + n - 3) / (n - 2));
            for (long long level = boundary - 1; level <= boundary + 2; level++) levels.insert(level);
        }

        long long best = LLONG_MAX;
        for (long long level : levels) {
            if (level < high) continue;
            long long need = n * level - total;
            long long biggest = level - low;
            long long rest = need - biggest;
            long long pairs = cost2 < 2LL * cost1 ? min(need / 2, rest) : 0;
            long long singles = need - 2 * pairs;
            long long price = pairs * cost2 + singles * cost1;
            best = min(best, price);
        }
        return (int)(best % 1000000007LL);
    }
};
