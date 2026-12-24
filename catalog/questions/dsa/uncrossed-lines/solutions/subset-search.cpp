#include <vector>
using namespace std;

class Solution {
public:
    int maxUncrossedLines(vector<int>& nums1, vector<int>& nums2) {
        int n = (int)nums1.size();
        int best = 0;
        // Each bit of mask says whether that top number is picked.
        for (long long mask = 0; mask < (1LL << n); mask++) {
            vector<int> picked;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) {
                    picked.push_back(nums1[i]);
                }
            }
            // Only a longer choice can beat best, so a shorter one is not checked.
            if ((int)picked.size() <= best) {
                continue;
            }
            // Walk the bottom row once, joining the picked numbers in order.
            int joined = 0;
            for (int y : nums2) {
                if (joined < (int)picked.size() && picked[joined] == y) {
                    joined++;
                }
            }
            if (joined == (int)picked.size()) {
                best = joined;
            }
        }
        return best;
    }
};
