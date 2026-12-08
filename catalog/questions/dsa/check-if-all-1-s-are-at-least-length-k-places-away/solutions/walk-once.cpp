#include <vector>
using namespace std;

class Solution {
public:
    bool kLengthApart(vector<int>& nums, int k) {
        int last = -1;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] == 1) {
                // Zeros between this 1 and the previous one: their positions minus one.
                if (last >= 0 && i - last - 1 < k) {
                    return false;
                }
                last = i;
            }
        }
        return true;
    }
};
