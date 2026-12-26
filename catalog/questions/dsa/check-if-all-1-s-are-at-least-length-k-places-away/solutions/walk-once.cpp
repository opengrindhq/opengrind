#include <vector>
using namespace std;

class Solution {
public:
    bool kLengthApart(vector<int>& nums, int k) {
        int last = -1;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] == 1) {
                if (last >= 0) {
                    // The gap: the boxes between this 1 and the last one, all zeros.
                    int gap = i - last - 1;
                    if (gap < k) {
                        return false;
                    }
                }
                last = i;
            }
        }
        return true;
    }
};
