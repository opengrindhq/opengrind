#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int waysToSplit(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        long long total = prefix[n];
        long long ways = 0;
        for (int a = 1; a < n - 1; a++) {
            // Valid middle cuts b: 2 * prefix[b] >= 2 * prefix[a] and 2 * prefix[b] <= total + prefix[a].
            int low = max(a + 1, (int)(lower_bound(prefix.begin(), prefix.end(), 2 * prefix[a]) - prefix.begin()));
            int high = min(n - 1, (int)(upper_bound(prefix.begin(), prefix.end(), (total + prefix[a]) / 2) - prefix.begin()) - 1);
            if (low <= high) {
                ways = (ways + (high - low + 1)) % MOD;
            }
        }
        return (int)ways;
    }
};
