#include <vector>
using namespace std;

class Solution {
public:
    int findMinimum(vector<int>& nums) {
        int answer = nums[0];
        for (int i = 0; i < (int)nums.size(); i++) {
            // Move j along until it meets a value smaller than nums[i], or runs off the end.
            int j = 0;
            while (j < (int)nums.size() && nums[j] >= nums[i]) {
                j++;
            }
            if (j == (int)nums.size()) { // nothing is smaller than nums[i]
                answer = nums[i];
                break;
            }
        }
        return answer;
    }
};
