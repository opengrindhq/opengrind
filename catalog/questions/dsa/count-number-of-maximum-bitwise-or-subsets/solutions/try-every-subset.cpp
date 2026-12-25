#include <vector>
using namespace std;

class Solution {
public:
    int countMaxOrSubsets(vector<int>& nums) {
        int n = nums.size();
        int best = 0, count = 0;
        for (int mask = 1; mask < (1 << n); mask++) {
            int total = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) {
                    total |= nums[i];
                }
            }
            if (total > best) {
                best = total;
                count = 1;
            } else if (total == best) {
                count += 1;
            }
        }
        return count;
    }
};
