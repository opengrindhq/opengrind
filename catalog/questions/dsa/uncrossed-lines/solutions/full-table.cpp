#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxUncrossedLines(vector<int>& nums1, vector<int>& nums2) {
        int m = nums2.size();
        // best[j] is the answer for the top numbers read so far and the first j bottom numbers.
        vector<int> best(m + 1, 0);
        for (int x : nums1) {
            int diag = 0;  // the previous answer for one fewer bottom number, from the row above
            for (int j = 1; j <= m; j++) {
                int above = best[j];
                if (x == nums2[j - 1]) {
                    best[j] = diag + 1;
                } else {
                    best[j] = max(above, best[j - 1]);
                }
                diag = above;
            }
        }
        return best[m];
    }
};
