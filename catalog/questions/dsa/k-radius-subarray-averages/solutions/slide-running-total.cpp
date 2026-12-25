#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getAverages(vector<int>& nums, int k) {
        int n = nums.size();
        long long size = 2LL * k + 1;
        vector<int> avgs(n, -1);
        if (size > n) {
            return avgs;
        }
        // The total can pass 2^31, so it is kept in a 64-bit integer.
        long long window = 0;
        for (long long j = 0; j < size; j++) {
            window += nums[j];
        }
        avgs[k] = (int)(window / size);
        for (int centre = k + 1; centre < n - k; centre++) {
            int entering = nums[centre + k];
            int leaving = nums[centre - k - 1];
            window += entering - leaving;
            avgs[centre] = (int)(window / size);
        }
        return avgs;
    }
};
