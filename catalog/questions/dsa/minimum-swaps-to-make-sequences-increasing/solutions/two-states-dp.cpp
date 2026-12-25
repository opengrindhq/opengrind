#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int minSwap(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size();
        int kept = 0;
        int swapped = 1;
        const int INF = 1e9;

        for (int i = 1; i < n; ++i) {
            bool straight = nums1[i - 1] < nums1[i] && nums2[i - 1] < nums2[i];
            bool crossed = nums1[i - 1] < nums2[i] && nums2[i - 1] < nums1[i];
            int new_kept = INF;
            int new_swapped = INF;

            if (straight) {
                new_kept = min(new_kept, kept);
                new_swapped = min(new_swapped, swapped + 1);
            }

            if (crossed) {
                new_kept = min(new_kept, swapped);
                new_swapped = min(new_swapped, kept + 1);
            }

            kept = new_kept;
            swapped = new_swapped;
        }

        return min(kept, swapped);
    }
};
