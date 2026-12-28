#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> arrayChange(vector<int>& nums, vector<vector<int>>& operations) {
        unordered_map<int, int> position;
        for (int i = 0; i < (int)nums.size(); i++) {
            position[nums[i]] = i;
        }
        for (auto& op : operations) {
            int oldValue = op[0], newValue = op[1];
            int i = position[oldValue];
            position.erase(oldValue);
            nums[i] = newValue;
            position[newValue] = i;
        }
        return nums;
    }
};
