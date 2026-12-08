#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int minSwap(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size();
        int no_swap = 0;
        int swap_cnt = 1;
        const int INF = 1e9;

        for (int i = 1; i < n; ++i) {
            int new_no_swap = INF;
            int new_swap = INF;

            if (nums1[i - 1] < nums1[i] && nums2[i - 1] < nums2[i]) {
                new_no_swap = min(new_no_swap, no_swap);
                new_swap = min(new_swap, swap_cnt + 1);
            }

            if (nums1[i - 1] < nums2[i] && nums2[i - 1] < nums1[i]) {
                new_no_swap = min(new_no_swap, swap_cnt);
                new_swap = min(new_swap, no_swap + 1);
            }

            no_swap = new_no_swap;
            swap_cnt = new_swap;
        }

        return min(no_swap, swap_cnt);
    }
};
