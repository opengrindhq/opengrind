#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimizeSquaredGapsAfterOneInsertion(vector<int>& nums) {
        long long total = 0, widest = 0;
        for (size_t i = 1; i < nums.size(); i++) {
            long long gap = (long long)nums[i] - nums[i - 1];
            total += gap * gap;
            long long size = gap < 0 ? -gap : gap;
            widest = max(widest, size);
        }
        return total - widest * widest / 2;
    }
};
