#include <vector>
using namespace std;

class Solution {
public:
    bool canReverseSort(vector<int>& nums) {
        vector<int> backwards;
        for (int at = (int)nums.size() - 1; at >= 0; at--) {
            backwards.push_back(nums[at]);
        }

        for (size_t i = 1; i < backwards.size(); i++) {
            int before = backwards[i - 1];
            int after = backwards[i];
            if (after < before) return false;
        }
        return true;
    }
};
