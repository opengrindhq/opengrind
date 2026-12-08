#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxIncreasingProduct(vector<int>& nums) {
        long long best = nums[0], maxHere = nums[0], minHere = nums[0];
        for (size_t i = 1; i < nums.size(); i++) {
            long long x = nums[i];
            if (nums[i] > nums[i - 1]) {
                long long a = x, b = maxHere * x, c = minHere * x;
                maxHere = max(a, max(b, c));
                minHere = min(a, min(b, c));
            } else {
                maxHere = minHere = x;
            }
            best = max(best, maxHere);
        }
        return best;
    }
};
