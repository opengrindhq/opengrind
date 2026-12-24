#include <vector>
using namespace std;

class Solution {
public:
    int numberOfArithmeticSlices(vector<int>& nums) {
        int n = nums.size();
        int count = 0;
        for (int start = 0; start < n - 2; start++) {
            for (int end = start + 2; end < n; end++) {
                int gap = nums[start + 1] - nums[start];
                bool same = true;
                for (int k = start + 2; k <= end; k++) {
                    int step = nums[k] - nums[k - 1];
                    if (step != gap) {
                        same = false;
                        break;
                    }
                }
                if (same) {
                    count++;
                }
            }
        }
        return count;
    }
};
