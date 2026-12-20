#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthOfLis(vector<int>& nums) {
        // best[i] is the longest rising run that ends at nums[i]. Alone, a value is a run of 1.
        vector<int> best(nums.size(), 1);
        for (size_t i = 0; i < nums.size(); i++) {
            for (size_t j = 0; j < i; j++) {
                // Only an earlier, strictly smaller value can come just before nums[i].
                if (nums[j] < nums[i]) {
                    best[i] = max(best[i], best[j] + 1);
                }
            }
        }
        return *max_element(best.begin(), best.end());
    }
};
