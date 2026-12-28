#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string optimalDivision(vector<int>& nums) {
        string result = to_string(nums[0]);
        if (nums.size() == 1) return result;
        if (nums.size() == 2) return result + "/" + to_string(nums[1]);
        // Every number after the first goes inside one bracket.
        result += "/(";
        for (size_t i = 1; i < nums.size(); i++) {
            int num = nums[i];
            if (i > 1) result += "/";
            result += to_string(num);
        }
        result += ")";
        return result;
    }
};
