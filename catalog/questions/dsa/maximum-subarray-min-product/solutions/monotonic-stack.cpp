#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumMinProduct(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];

        vector<int> left(n), right(n), pending;
        for (int i = 0; i < n; i++) {
            while (!pending.empty() && nums[pending.back()] >= nums[i]) pending.pop_back();
            left[i] = pending.empty() ? 0 : pending.back() + 1;
            pending.push_back(i);
        }

        pending.clear();
        for (int i = n - 1; i >= 0; i--) {
            while (!pending.empty() && nums[pending.back()] >= nums[i]) pending.pop_back();
            right[i] = pending.empty() ? n - 1 : pending.back() - 1;
            pending.push_back(i);
        }

        long long best = 0;
        for (int i = 0; i < n; i++) {
            long long spanSum = prefix[right[i] + 1] - prefix[left[i]];
            best = max(best, (long long)nums[i] * spanSum);
        }
        return (int)(best % MOD);
    }
};
