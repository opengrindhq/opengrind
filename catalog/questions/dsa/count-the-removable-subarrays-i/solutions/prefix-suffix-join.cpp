#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int incremovableSubarrayCount(vector<int>& nums) {
        int n = nums.size();
        int p = 1;
        while (p < n && nums[p - 1] < nums[p]) p++;
        int s = n - 1;
        while (s > 0 && nums[s - 1] < nums[s]) s--;
        int count = 0;
        for (int l = 0; l <= min(p, n - 1); l++) {
            int found = 0;
            for (int r = l; r < n; r++) {
                if (r + 1 < s) continue;
                if (l == 0 || r == n - 1 || nums[l - 1] < nums[r + 1]) found++;
            }
            count += found;
        }
        return count;
    }
};
