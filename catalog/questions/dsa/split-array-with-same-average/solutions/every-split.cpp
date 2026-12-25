#include <vector>
using namespace std;

class Solution {
public:
    bool splitArraySameAverage(vector<int>& nums) {
        int n = nums.size();
        int total = 0;
        for (int x : nums) total += x;
        // Each mask picks group A. The averages match exactly when part / size == total / n.
        for (int mask = 1; mask < (1 << n) - 1; mask++) {
            int size = 0;
            int part = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) {
                    size++;
                    part += nums[i];
                }
            }
            // The same test multiplied out, so nothing is rounded.
            int scaled = part * n;
            int needed = total * size;
            if (scaled == needed) return true;
        }
        return false;
    }
};
