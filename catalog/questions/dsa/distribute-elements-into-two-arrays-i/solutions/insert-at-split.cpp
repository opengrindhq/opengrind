#include <vector>
using namespace std;

class Solution {
public:
    vector<int> resultArray(vector<int>& nums) {
        vector<int> result{nums[0], nums[1]};
        int split = 1;  // first is the places before split, second is the rest
        for (size_t i = 2; i < nums.size(); i++) {
            int endFirst = result[split - 1], endSecond = result.back();
            if (endFirst > endSecond) {
                result.insert(result.begin() + split, nums[i]);  // all of second slides one place right
                split++;
            } else {
                result.push_back(nums[i]);
            }
        }
        return result;
    }
};
