#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    double findMaxAverage(vector<int>& nums, int k) {
        long long best = LLONG_MIN;
        for (int start = 0; start + k <= (int)nums.size(); start++) {
            long long total = 0;  // every number of this block, from scratch
            for (int j = start; j < start + k; j++) total += nums[j];
            if (total > best) best = total;
        }
        return (double)best / k;
    }
};
