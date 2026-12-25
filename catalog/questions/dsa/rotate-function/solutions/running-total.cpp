#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxRotateFunction(vector<int>& nums) {
        long long n = (long long)nums.size();
        long long total = 0, value = 0;
        for (long long i = 0; i < n; i++) {
            total += nums[i];
            value += i * nums[i];
        }
        long long best = value;
        for (long long k = 1; k < n; k++) {
            long long last = n - k;  // the element at the end now, which moves to the front
            long long moved = nums[last];
            // Count every element once more, then take away all n copies of the one that moves to index 0.
            value += total - n * moved;
            best = max(best, value);
        }
        return best;
    }
};
