#include <vector>
using namespace std;

class Solution {
public:
    int waysToSplitArray(vector<int>& nums) {
        int n = nums.size();
        int count = 0;
        // The last position is not a cut: nothing would be left on the right.
        for (int i = 0; i < n - 1; i++) {
            // Sums can reach 10 billion, so they need a 64-bit type.
            long long left = 0;
            for (int j = 0; j <= i; j++) {
                left += nums[j];
            }
            long long right = 0;
            for (int j = i + 1; j < n; j++) {
                right += nums[j];
            }
            if (left >= right) {
                count++;
            }
        }
        return count;
    }
};
