#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numSubseq(vector<int>& nums, int target) {
        const long long MOD = 1000000007LL;
        // Only short lists can finish, so 62 bits are plenty.
        int n = min((int)nums.size(), 62);
        long long count = 0;
        for (long long mask = 1; mask < (1LL << n); mask++) {
            // Each bit of mask says whether that position is in the group.
            vector<int> chosen;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) chosen.push_back(nums[i]);
            }
            int smallest = *min_element(chosen.begin(), chosen.end());
            int largest = *max_element(chosen.begin(), chosen.end());
            int ends = smallest + largest;
            if (ends <= target) count++;
        }
        return (int)(count % MOD);
    }
};
