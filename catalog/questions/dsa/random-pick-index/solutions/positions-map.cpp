#include <cstdlib>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    unordered_map<int, vector<int>> positions;

public:
    Solution(vector<int>& nums) {
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            positions[value].push_back(i);
        }
    }

    int pick(int target) {
        vector<int>& matches = positions[target];
        int slot = rand() % matches.size();
        return matches[slot];
    }
};
