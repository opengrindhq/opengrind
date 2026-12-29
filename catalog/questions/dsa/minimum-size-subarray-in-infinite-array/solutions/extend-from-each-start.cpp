#include <vector>
using namespace std;

class Solution {
public:
    int minSizeSubarray(vector<int>& nums, int target) {
        int n = nums.size();
        int best = -1;
        for (int start = 0; start < n; start++) {
            int total = 0;
            int length = 0;
            while (total < target) {
                total += nums[(start + length) % n];
                length++;
            }
            if (total == target && (best == -1 || length < best)) best = length;
        }
        return best;
    }
};
