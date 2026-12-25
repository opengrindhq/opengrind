#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumSubarraySum(vector<int>& nums, int k) {
        long long best = 0;
        bool found = false;
        for (size_t i = 0; i < nums.size(); i++) {
            long long total = 0;
            for (size_t j = i; j < nums.size(); j++) {
                total += nums[j];  // the sum of the run from i to j
                long long gap = llabs((long long)nums[i] - nums[j]);
                if (gap == k && (!found || total > best)) {
                    best = total;
                    found = true;
                }
            }
        }
        return found ? best : 0;
    }
};
