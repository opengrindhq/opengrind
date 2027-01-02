#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumOr(vector<int>& nums, int k) {
        int n = nums.size();
        vector<long long> suffix(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) {
            suffix[i] = suffix[i + 1] | nums[i];
        }
        long long best = 0, prefix = 0;
        for (int i = 0; i < n; i++) {
            long long after = suffix[i + 1];
            long long others = prefix | after;
            long long doubled = (long long)nums[i] << k;
            long long candidate = others | doubled;
            best = max(best, candidate);
            prefix |= nums[i];
        }
        return best;
    }
};
