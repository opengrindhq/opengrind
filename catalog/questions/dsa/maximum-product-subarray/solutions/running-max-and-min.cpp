#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(vector<int>& nums) {
        long long largest = nums[0], smallest = nums[0], best = nums[0];
        for (size_t i = 1; i < nums.size(); i++) {
            long long x = nums[i];
            // A run ending here is x alone, or a run that ended just before, times x.
            long long fromLargest = largest * x;
            long long fromSmallest = smallest * x;
            // A negative x turns the smallest product into the largest, so both are kept.
            largest = max(x, max(fromLargest, fromSmallest));
            smallest = min(x, min(fromLargest, fromSmallest));
            best = max(best, largest);
        }
        return (int)best;
    }
};
