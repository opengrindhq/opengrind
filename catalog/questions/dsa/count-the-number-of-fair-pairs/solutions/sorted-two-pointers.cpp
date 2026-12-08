#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countFairPairs(vector<int>& nums, int lower, int upper) {
        vector<int> values(nums);
        sort(values.begin(), values.end());
        return atMost(values, upper) - atMost(values, (long long)lower - 1);
    }

private:
    // Pairs whose sum is at most limit. The two ends walk inward.
    long long atMost(const vector<int>& values, long long limit) {
        long long total = 0;
        int lo = 0, hi = (int)values.size() - 1;
        while (lo < hi) {
            if ((long long)values[lo] + values[hi] <= limit) {
                total += hi - lo;
                lo++;
            } else {
                hi--;
            }
        }
        return total;
    }
};
