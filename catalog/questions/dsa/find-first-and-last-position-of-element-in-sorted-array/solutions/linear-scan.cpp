#include <vector>
using namespace std;

class Solution {
public:
    vector<int> searchRange(vector<int>& nums, int target) {
        vector<int> positions;
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            if (value == target) {
                positions.push_back(i);
            }
        }
        if (positions.empty()) {
            return {-1, -1};
        }
        return {positions.front(), positions.back()};
    }
};
