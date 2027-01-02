#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(vector<int>& nums, int k, int limit) {
        best = -1;
        extend(nums, k, limit, 0, 1, 0, 1);
        return best;
    }

private:
    int best = -1;

    // One subsequence: its alternating sum, its product, and the sign of the number that comes next.
    void extend(const vector<int>& nums, int k, int limit, int start, int sign, int total, int product) {
        bool fits = start > 0 && total == k && product <= limit;  // start is 0 only when nothing is taken
        if (fits) best = max(best, product);
        for (int i = start; i < (int)nums.size(); i++) {
            int change = sign * nums[i];
            // Any product over the limit is kept as limit + 1. Times 0 it is still 0.
            extend(nums, k, limit, i + 1, -sign, total + change, min(product * nums[i], limit + 1));
        }
    }
};
