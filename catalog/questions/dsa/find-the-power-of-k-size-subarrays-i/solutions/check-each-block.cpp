#include <vector>
using namespace std;

class Solution {
public:
    vector<int> resultsArray(vector<int>& nums, int k) {
        vector<int> result;
        for (int start = 0; start + k <= (int)nums.size(); start++) {
            int end = start + k - 1;
            int score = nums[end];
            for (int i = start + 1; i <= end; i++) {
                int step = nums[i] - nums[i - 1];
                if (step != 1) {
                    score = -1;
                    break;
                }
            }
            result.push_back(score);
        }
        return result;
    }
};
