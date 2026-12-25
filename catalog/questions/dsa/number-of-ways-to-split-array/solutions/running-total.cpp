#include <vector>
using namespace std;

class Solution {
public:
    int waysToSplitArray(vector<int>& nums) {
        int n = nums.size();
        // Sums can reach 10 billion, so they need a 64-bit type.
        long long total = 0;
        for (int x : nums) {
            total += x;
        }
        long long left = 0;
        int count = 0;
        // The last position is not a cut: nothing would be left on the right.
        for (int i = 0; i < n - 1; i++) {
            int x = nums[i];  // the one number that crosses to the left part
            left += x;
            long long right = total - left;
            if (left >= right) {
                count++;
            }
        }
        return count;
    }
};
