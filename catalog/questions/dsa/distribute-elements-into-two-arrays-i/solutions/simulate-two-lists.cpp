#include <vector>
using namespace std;

class Solution {
public:
    vector<int> resultArray(vector<int>& nums) {
        vector<int> first{nums[0]}, second{nums[1]};
        for (size_t i = 2; i < nums.size(); i++) {
            if (first.back() > second.back()) {
                first.push_back(nums[i]);
            } else {
                second.push_back(nums[i]);
            }
        }
        first.insert(first.end(), second.begin(), second.end());
        return first;
    }
};
