#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int n = nums.size();
        int ones = count(nums.begin(), nums.end(), 1);
        if (ones > 0) return n - ones;

        int best = n + 1;
        for (int start = 0; start < n; start++) {
            int g = 0;
            for (int end = start; end < n; end++) {
                g = std::gcd(g, nums[end]);
                if (g == 1) {
                    best = min(best, end - start + 1);
                    break;
                }
            }
        }
        if (best > n) return -1;
        return best - 1 + n - 1;
    }
};
