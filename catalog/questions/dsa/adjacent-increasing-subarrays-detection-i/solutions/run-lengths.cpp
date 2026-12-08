#include <vector>
using namespace std;

class Solution {
public:
    bool hasIncreasingSubarrays(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> run(n, 1); // length of the strictly increasing stretch that ends at each index
        for (int i = 1; i < n; i++) {
            if (nums[i] > nums[i - 1]) run[i] = run[i - 1] + 1;
        }
        for (int a = 0; a + 2 * k <= n; a++) {
            if (run[a + k - 1] >= k && run[a + 2 * k - 1] >= k) return true;
        }
        return false;
    }
};
