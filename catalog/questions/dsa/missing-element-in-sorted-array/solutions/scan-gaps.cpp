#include <vector>
using namespace std;

class Solution {
public:
    int missingElement(vector<int>& nums, int k) {
        // k is how many missing numbers are still to go. Each gap that is too small uses up some of them.
        for (int i = 1; i < (int)nums.size(); i++) {
            int before = nums[i - 1];
            int gap = nums[i] - before - 1;
            if (k <= gap) {
                int answer = before + k;
                return answer;
            }
            k -= gap;
        }
        // Past the last value every number is missing.
        int answer = nums.back() + k;
        return answer;
    }
};
