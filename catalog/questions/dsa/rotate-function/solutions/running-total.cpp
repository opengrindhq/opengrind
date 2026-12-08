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
        // One rotation adds the total to the value, and takes back n times the element that moves to the front.
        for (long long k = 1; k < n; k++) {
            value += total - n * nums[n - k];
            best = max(best, value);
        }
        return best;
    }
};
