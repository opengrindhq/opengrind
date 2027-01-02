#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxNonDecreasingLength(vector<int>& nums1, vector<int>& nums2) {
        // Longest run ending at the current position on the value from nums1, and on the value from nums2.
        int ending1 = 1, ending2 = 1, best = 1;
        for (size_t i = 1; i < nums1.size(); i++) {
            int before1 = nums1[i - 1], before2 = nums2[i - 1];
            int lengths[2];
            for (int row = 0; row < 2; row++) {
                int value = row == 0 ? nums1[i] : nums2[i];
                // A value above this one can't come before it, so it passes on no run.
                int from1 = before1 <= value ? ending1 : 0;
                int from2 = before2 <= value ? ending2 : 0;
                int earlier = max(from1, from2);
                int length = earlier + 1;
                best = max(best, length);
                lengths[row] = length;
            }
            // Only now: both new lengths needed both old ones.
            ending1 = lengths[0];
            ending2 = lengths[1];
        }
        return best;
    }
};
