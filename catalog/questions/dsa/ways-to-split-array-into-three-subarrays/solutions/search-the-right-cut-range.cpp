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
            long long left = prefix[a];
            long long half = (total - left) / 2;
            // The middle must reach the left's sum, and take at most half of what the left leaves.
            // So the total before the second cut lies between least and most.
            long long least = left + left;
            long long most = left + half;
            int low = max(a + 1, (int)(lower_bound(prefix.begin(), prefix.end(), least) - prefix.begin()));
            int high = min(n - 1, (int)(upper_bound(prefix.begin(), prefix.end(), most) - prefix.begin()) - 1);
            if (low <= high) {
                ways = (ways + (high - low + 1)) % MOD;
            }
        }
        return (int)ways;
    }
};
