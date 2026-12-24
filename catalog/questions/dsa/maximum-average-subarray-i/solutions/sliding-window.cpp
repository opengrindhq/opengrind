#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double findMaxAverage(vector<int>& nums, int k) {
        long long window = 0;
        for (int i = 0; i < k; i++) window += nums[i];
        long long best = window;
        for (int i = k; i < (int)nums.size(); i++) {
            int entering = nums[i];
            int leaving = nums[i - k];
            window += entering - leaving;
            best = max(best, window);
        }
        return (double)best / k;
    }
};
