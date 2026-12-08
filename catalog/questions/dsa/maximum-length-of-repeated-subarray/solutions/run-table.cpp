#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int findLength(vector<int>& nums1, vector<int>& nums2) {
        int m = nums2.size();
        int best = 0;
        vector<int> prev(m + 1, 0), cur(m + 1, 0);
        for (int a : nums1) {
            for (int j = 1; j <= m; j++) {
                cur[j] = (a == nums2[j - 1]) ? prev[j - 1] + 1 : 0;
                best = max(best, cur[j]);
            }
            swap(prev, cur);
        }
        return best;
    }
};
