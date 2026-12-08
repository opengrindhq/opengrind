#include <vector>
using namespace std;

class Solution {
public:
    vector<int> goodIndices(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> dec(n, 1), inc(n, 1), out;
        for (int p = 1; p < n; p++) {
            if (nums[p - 1] >= nums[p]) dec[p] = dec[p - 1] + 1;
        }
        for (int p = n - 2; p >= 0; p--) {
            if (nums[p] <= nums[p + 1]) inc[p] = inc[p + 1] + 1;
        }
        for (int i = k; i < n - k; i++) {
            if (dec[i - 1] >= k && inc[i + 1] >= k) out.push_back(i);
        }
        return out;
    }
};
