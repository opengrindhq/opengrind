#include <vector>
using namespace std;

class Solution {
public:
    vector<int> goodIndices(vector<int>& nums, int k) {
        int n = nums.size();
        // dec[p]: length of the non-increasing run that ends at position p.
        // inc[p]: length of the non-decreasing run that starts at position p.
        vector<int> dec(n, 1), inc(n, 1), out;
        for (int p = 1; p < n; p++) {
            int q = p - 1;
            if (nums[q] >= nums[p]) dec[p] = dec[q] + 1;
        }
        for (int p = n - 2; p >= 0; p--) {
            int q = p + 1;
            if (nums[p] <= nums[q]) inc[p] = inc[q] + 1;
        }
        for (int i = k; i < n - k; i++) {
            int before = dec[i - 1], after = inc[i + 1];
            if (before >= k && after >= k) out.push_back(i);
        }
        return out;
    }
};
