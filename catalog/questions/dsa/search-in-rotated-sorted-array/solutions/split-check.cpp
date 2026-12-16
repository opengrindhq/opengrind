#include <vector>
using namespace std;

class Solution {
public:
    int search(vector<int>& nums, int target) {
        int lo = 0, hi = (int)nums.size() - 1;
        while (lo <= hi) {
            int mid = lo + (hi - lo) / 2;
            int first = nums[lo], middle = nums[mid], last = nums[hi];
            if (middle == target) return mid;
            if (first <= middle) {
                // The left side is in increasing order: keep it only if the target lies inside it.
                if (first <= target && target < middle) hi = mid - 1;
                else lo = mid + 1;
            } else {
                // The right side is in increasing order: keep it only if the target lies inside it.
                if (middle < target && target <= last) lo = mid + 1;
                else hi = mid - 1;
            }
        }
        return -1;
    }
};
