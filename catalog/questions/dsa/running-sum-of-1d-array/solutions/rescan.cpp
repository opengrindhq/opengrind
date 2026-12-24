#include <vector>
using namespace std;

class Solution {
public:
    vector<int> runningSum(vector<int>& nums) {
        vector<int> result;
        for (int i = 0; i < (int)nums.size(); i++) {
            int total = 0;  // start again from position 0
            for (int j = 0; j <= i; j++) {
                total += nums[j];
            }
            result.push_back(total);
        }
        return result;
    }
};
