#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    bool find132pattern(vector<int>& nums) {
        int low = INT_MAX;  // the smallest value before j
        int n = nums.size();
        for (int j = 0; j < n; j++) {
            int high = nums[j];
            for (int k = j + 1; k < n; k++) {
                if (low < nums[k] && nums[k] < high) {
                    return true;
                }
            }
            low = min(low, high);
        }
        return false;
    }
};
