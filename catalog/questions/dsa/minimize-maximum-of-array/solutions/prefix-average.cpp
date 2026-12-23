#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimizeArrayValue(vector<int>& nums) {
        long long best = 0, total = 0;
        for (int size = 1; size <= (int)nums.size(); size++) {
            total += nums[size - 1];
            // The first `size` values keep this many units between them, so one must reach their average, rounded up.
            long long needed = (total + size - 1) / size;
            best = max(best, needed);
        }
        return (int)best;
    }
};
