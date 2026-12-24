#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> removeDuplicates(vector<int>& nums) {
        vector<int> kept;
        for (size_t i = 0; i < nums.size(); i++) {
            int x = nums[i];
            auto copies = count(nums.begin(), nums.begin() + i, x);
            if (copies < 2) {
                kept.push_back(x);
            }
        }
        return kept;
    }
};
