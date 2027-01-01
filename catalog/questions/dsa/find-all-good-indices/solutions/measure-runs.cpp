#include <vector>
using namespace std;

class Solution {
public:
    vector<int> goodIndices(vector<int>& nums, int k) {
        int n = nums.size();
        // dec[end]: length of the non-increasing run that ends at position end.
        // inc[start]: length of the non-decreasing run that starts at position start.
        vector<int> dec(n, 1), inc(n, 1), out;
        for (int end = 1; end < n; end++) {
            int prev = end - 1;
            if (nums[prev] >= nums[end]) dec[end] = dec[prev] + 1;
        }
        for (int start = n - 2; start >= 0; start--) {
            int nxt = start + 1;
            if (nums[start] <= nums[nxt]) inc[start] = inc[nxt] + 1;
        }
        for (int i = k; i < n - k; i++) {
            int before = dec[i - 1], after = inc[i + 1];
            if (before >= k && after >= k) out.push_back(i);
        }
        return out;
    }
};
