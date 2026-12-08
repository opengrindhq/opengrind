#include <vector>
using namespace std;

class Solution {
public:
    int minSwapsToMaximizeLast(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size();
        int best = -1;
        for (int swapLast = 0; swapLast < 2; swapLast++) {
            // The final last values are fixed by this choice, and the swap at the last index costs one.
            int top1 = swapLast ? nums2[n - 1] : nums1[n - 1];
            int top2 = swapLast ? nums1[n - 1] : nums2[n - 1];
            int cost = swapLast;
            bool feasible = true;
            for (int i = 0; i < n - 1; i++) {
                bool keep = nums1[i] <= top1 && nums2[i] <= top2;
                bool swap = nums2[i] <= top1 && nums1[i] <= top2;
                if (keep) continue;
                if (swap) {
                    cost++;
                } else {
                    feasible = false;
                    break;
                }
            }
            if (feasible && (best < 0 || cost < best)) best = cost;
        }
        return best;
    }
};
