#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> twoSum(vector<int>& nums, int target) {
        unordered_map<int, int> seen;
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            int need = target - value; // the only value that finishes a pair with this one
            auto found = seen.find(need);
            if (found != seen.end()) {
                int j = found->second;
                return {j, i};
            }
            seen[value] = i;
        }
        return {};
    }
};
