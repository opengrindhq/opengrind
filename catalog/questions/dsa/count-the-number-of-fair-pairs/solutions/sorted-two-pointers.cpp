#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countFairPairs(vector<int>& nums, int lower, int upper) {
        vector<int> values(nums);
        sort(values.begin(), values.end());
        long long upToUpper = atMost(values, upper);
        long long belowLower = atMost(values, (long long)lower - 1);
        return upToUpper - belowLower;
    }

private:
    // Pairs whose sum is at most limit. The two ends walk inward.
    long long atMost(const vector<int>& values, long long limit) {
        long long total = 0;
        int lo = 0, hi = (int)values.size() - 1;
        while (lo < hi) {
            int partners = hi - lo;  // every position after lo, up to hi
            long long pairSum = (long long)values[lo] + values[hi];
            if (pairSum <= limit) {
                // Within the limit with the largest partner, so within it with every partner.
                total += partners;
                lo++;
            } else {
                hi--;
            }
        }
        return total;
    }
};
