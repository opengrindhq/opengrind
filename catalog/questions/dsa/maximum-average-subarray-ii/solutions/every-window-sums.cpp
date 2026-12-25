#include <limits>
#include <vector>
using namespace std;

class Solution {
public:
    double maxAverage(vector<int>& nums, int k) {
        // Try every run of at least k entries, using running totals for each sum.
        int n = (int)nums.size();
        vector<int> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        double best = -numeric_limits<double>::infinity();
        for (int start = 0; start < n; start++) {
            for (int end = start + k; end <= n; end++) {
                int total = prefix[end] - prefix[start];
                int length = end - start;
                double average = (double)total / length;
                if (average > best) best = average;
            }
        }
        return best;
    }
};
