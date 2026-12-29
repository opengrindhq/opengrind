#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimizeSquaredGapsAfterOneInsertion(vector<int>& nums) {
        long long total = 0, widest = 0;
        for (size_t i = 1; i < nums.size(); i++) {
            long long left = nums[i - 1], right = nums[i];
            long long gap = llabs(right - left);
            long long square = gap * gap;
            total += square;
            widest = max(widest, gap);
        }
        // Cutting a gap in the middle saves half its square, rounded down, so the widest gap saves the most.
        long long saving = widest * widest / 2;
        return total - saving;
    }
};
