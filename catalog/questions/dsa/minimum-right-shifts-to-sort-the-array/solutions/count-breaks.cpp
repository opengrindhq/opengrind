#include <vector>
using namespace std;

class Solution {
public:
    int minimumRightShifts(vector<int>& nums) {
        int n = (int)nums.size();
        int drops = 0;
        int at = n - 1;
        for (int i = 0; i < n; i++) {
            // After the last value comes the first one: the row is read as a ring.
            int j = (i + 1) % n;
            int value = nums[i];
            int after = nums[j];
            if (value > after) {
                drops++;
                at = i;
            }
        }
        if (drops > 1) {
            return -1;
        }
        // The values after the drop must all come round to the front, one for each shift.
        return n - 1 - at;
    }
};
