#include <vector>
using namespace std;

class Solution {
public:
    int findDuplicate(vector<int>& nums) {
        int low = 1, high = (int)nums.size() - 1;
        while (low < high) {
            int mid = (low + high) / 2;
            // Values 1..mid can hold at most mid distinct numbers, so extra copies here mean the repeat is <= mid.
            int at_most_mid = 0;
            for (int x : nums) {
                if (x <= mid) at_most_mid++;
            }
            if (at_most_mid > mid) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return low;
    }
};
