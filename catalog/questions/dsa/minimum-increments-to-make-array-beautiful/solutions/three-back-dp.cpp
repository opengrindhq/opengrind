#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minIncrementOperations(vector<int>& nums, int k) {
        int n = nums.size();
        // best[i]: the least cost when entry i is raised to k and every run of three ending before it is covered.
        vector<long long> best(n, 0);
        for (int i = 0; i < n; i++) {
            long long cost = max(0, k - nums[i]);
            if (i <= 2) {
                best[i] = cost;
            } else {
                best[i] = cost + min({best[i - 1], best[i - 2], best[i - 3]});
            }
        }
        return min({best[n - 3], best[n - 2], best[n - 1]});
    }
};
