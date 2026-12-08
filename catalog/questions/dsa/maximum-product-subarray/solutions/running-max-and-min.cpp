#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(vector<int>& nums) {
        long long largest = nums[0], smallest = nums[0], best = nums[0];
        for (size_t i = 1; i < nums.size(); i++) {
            long long x = nums[i];
            long long a = x, b = largest * x, c = smallest * x;
            // A negative value swaps the roles of the largest and smallest running products.
            largest = max(a, max(b, c));
            smallest = min(a, min(b, c));
            best = max(best, largest);
        }
        return (int)best;
    }
};
