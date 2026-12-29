#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int n = nums.size();
        int ones = 0;
        for (int x : nums) {
            if (x == 1) ones++;
        }
        if (ones > 0) return n - ones;

        int best = n + 1; // longer than any run, so it means none found yet
        for (int start = 0; start < n; start++) {
            int g = 0;
            for (int end = start; end < n; end++) {
                g = std::gcd(g, nums[end]);
                if (g == 1) {
                    int length = end - start + 1;
                    best = min(best, length);
                    break;
                }
            }
        }
        if (best > n) return -1;
        int make = best - 1; // moves to make the first 1
        int spread = n - 1; // one move for every other value
        return make + spread;
    }
};
