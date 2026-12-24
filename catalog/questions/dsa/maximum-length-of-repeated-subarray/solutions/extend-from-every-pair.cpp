#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findLength(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size(), m = nums2.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int k = 0;  // values matched side by side from i and j
                while (i + k < n && j + k < m && nums1[i + k] == nums2[j + k]) {
                    k++;
                }
                best = max(best, k);
            }
        }
        return best;
    }
};
