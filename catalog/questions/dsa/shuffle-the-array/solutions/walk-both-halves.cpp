#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shuffle(vector<int>& nums, int n) {
        vector<int> result;
        result.reserve(2 * n);
        for (int i = 0; i < n; i++) {
            int partner = n + i;
            result.push_back(nums[i]);
            result.push_back(nums[partner]);
        }
        return result;
    }
};
