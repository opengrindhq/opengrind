#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findDuplicates(vector<int>& nums) {
        vector<int> result;
        for (size_t k = 0; k < nums.size(); ++k) {
            int x = abs(nums[k]);
            int i = x - 1;
            if (nums[i] < 0) {
                result.push_back(x);
            } else {
                nums[i] = -nums[i];
            }
        }
        return result;
    }
};
