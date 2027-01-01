#include <vector>
using namespace std;

class Solution {
public:
    vector<int> resultArray(vector<int>& nums) {
        vector<int> first{nums[0]}, second{nums[1]};
        for (size_t i = 2; i < nums.size(); i++) {
            int endFirst = first.back(), endSecond = second.back();
            if (endFirst > endSecond) {
                first.push_back(nums[i]);
            } else {
                second.push_back(nums[i]);
            }
        }
        vector<int> result = first;
        result.insert(result.end(), second.begin(), second.end());
        return result;
    }
};
