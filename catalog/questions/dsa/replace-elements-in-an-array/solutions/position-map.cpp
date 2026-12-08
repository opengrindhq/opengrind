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
            int i = position[op[0]];
            position.erase(op[0]);
            nums[i] = op[1];
            position[op[1]] = i;
        }
        return nums;
    }
};
