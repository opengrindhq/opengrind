#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    int n = 0, best = INT_MAX;
    vector<bool> used;
    vector<int> order;  // order[i]: the nums2 value paired with nums1[i]
    vector<int> added;  // added[i]: the XOR of that pair
    vector<int> sums;   // sums[i]: the total of the first i pairs

    void place(vector<int>& nums1, vector<int>& nums2, int i) {
        if (i == n) {
            int total = sums[n];
            int least = min(best, total);
            best = least;
            return;
        }
        for (int j = 0; j < n; j++) {
            if (!used[j]) {
                used[j] = true;
                order[i] = nums2[j];
                added[i] = nums1[i] ^ nums2[j];
                sums[i + 1] = sums[i] + added[i];
                place(nums1, nums2, i + 1);
                used[j] = false;
            }
        }
    }

public:
    int smallestXorSum(vector<int>& nums1, vector<int>& nums2) {
        n = (int)nums1.size();
        used.assign(n, false);
        order.assign(n, 0);
        added.assign(n, 0);
        sums.assign(n + 1, 0);
        best = INT_MAX;
        place(nums1, nums2, 0);
        return best;
    }
};
