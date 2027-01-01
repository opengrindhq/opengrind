#include <vector>
using namespace std;

class Solution {
    static const int MOD = 1000000007;

    // The good splits that take the choices so far and go on to index i or further.
    int extend(const vector<int>& nums1, const vector<int>& nums2, size_t i, int diff) {
        if (i == nums1.size()) return 0;
        int good = 0;
        const int changes[2] = {nums1[i], -nums2[i]};
        for (int change : changes) {
            int after = diff + change;  // nums1's side less nums2's side
            if (after == 0) good += 1;
            good = (good + extend(nums1, nums2, i + 1, after)) % MOD;
        }
        return good;
    }

public:
    int countBalancedWays(vector<int>& nums1, vector<int>& nums2) {
        int total = 0;
        for (size_t start = 0; start < nums1.size(); start++) {
            int found = extend(nums1, nums2, start, 0);
            int tally = total + found;
            total = tally % MOD;
        }
        return total;
    }
};
