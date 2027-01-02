#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minSwapsToMaximizeLast(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size();
        int best = -1;
        // Each number below 2^n is one set of swaps: its bit i says whether index i is swapped.
        // A 64-bit number holds the sets of up to 62 indices, far more than this could ever finish.
        long long sets = 1LL << min(n, 62);
        for (long long chosen = 0; chosen < sets; chosen++) {
            vector<int> arr1 = nums1, arr2 = nums2;
            int swaps = 0;
            for (int i = 0; i < min(n, 62); i++) {
                if (chosen >> i & 1) {
                    swap(arr1[i], arr2[i]);
                    swaps++;
                }
            }
            int big1 = *max_element(arr1.begin(), arr1.end());
            int big2 = *max_element(arr2.begin(), arr2.end());
            bool works = arr1[n - 1] == big1 && arr2[n - 1] == big2;
            if (works && (best < 0 || swaps < best)) best = swaps;
        }
        return best;
    }
};
