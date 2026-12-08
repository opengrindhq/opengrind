#include <cstdlib>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    unordered_map<int, vector<int>> positions;

public:
    Solution(vector<int>& nums) {
        for (int i = 0; i < (int)nums.size(); i++) {
            positions[nums[i]].push_back(i);
        }
    }

    int pick(int target) {
        vector<int>& list = positions[target];
        return list[rand() % list.size()];
    }
};
