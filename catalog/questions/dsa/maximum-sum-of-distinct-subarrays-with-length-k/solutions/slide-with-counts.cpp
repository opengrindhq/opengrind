#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumSubarraySum(vector<int>& nums, int k) {
        // How many times each value appears in the window.
        unordered_map<int, int> counts;
        long long total = 0;
        long long best = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            counts[value]++;
            total += value;
            if (i >= k) {
                // The window is k long again once the value that falls out is removed.
                int leaving = nums[i - k];
                total -= leaving;
                if (--counts[leaving] == 0) counts.erase(leaving);
            }
            // The window is all different exactly when it holds k distinct values.
            if ((int)counts.size() == k) best = max(best, total);
        }
        return best;
    }
};
