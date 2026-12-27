#include <vector>
using namespace std;

class Solution {
public:
    bool hasIncreasingSubarrays(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> stretch(n, 1); // how many values the rising stretch ending at each index holds
        for (int i = 1; i < n; i++) {
            if (nums[i] > nums[i - 1]) stretch[i] = stretch[i - 1] + 1;
        }
        for (int a = 0; a + 2 * k <= n; a++) {
            int first = stretch[a + k - 1];
            int second = stretch[a + 2 * k - 1];
            if (first >= k && second >= k) return true;
        }
        return false;
    }
};
