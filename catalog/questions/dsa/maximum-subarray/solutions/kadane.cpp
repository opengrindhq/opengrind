#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSubArray(vector<int>& nums) {
        int n = (int)nums.size();
        int current = nums[0];  // the best total of a run that ends at number i
        int best = nums[0];
        for (int i = 1; i < n; i++) {
            // A run that ends here either extends the best run before it or starts fresh at this number.
            int extended = current + nums[i];
            current = max(nums[i], extended);
            best = max(best, current);
        }
        return best;
    }
};
