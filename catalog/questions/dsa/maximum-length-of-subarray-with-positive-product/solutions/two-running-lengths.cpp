#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int getMaxLen(vector<int>& nums) {
        int pos = 0, neg = 0, best = 0;
        for (size_t i = 0; i < nums.size(); i++) {
            int x = nums[i];
            if (x == 0) {
                pos = 0;
                neg = 0;
            } else if (x > 0) {
                pos = pos + 1;
                neg = neg > 0 ? neg + 1 : 0;
            } else {
                int newPos = neg > 0 ? neg + 1 : 0;
                neg = pos + 1;
                pos = newPos;
            }
            best = max(best, pos);
        }
        return best;
    }
};
