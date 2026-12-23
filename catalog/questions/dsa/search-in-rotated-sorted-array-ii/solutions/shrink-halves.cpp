#include <vector>
using namespace std;

class Solution {
public:
    bool search(vector<int>& nums, int target) {
        int low = 0, high = (int)nums.size() - 1;
        while (low <= high) {
            int mid = low + (high - low) / 2;
            int first = nums[low], middle = nums[mid], last = nums[high];
            if (middle == target) return true;
            if (first == middle) {
                // A tie hides which half is in order. The left end is not the target either, so drop only that.
                low++;
            } else if (first < middle) {
                // The left half is in order: keep it only if the target lies in its range.
                if (first <= target && target < middle) {
                    high = mid - 1;
                } else {
                    low = mid + 1;
                }
            } else {
                // The right half is in order: keep it only if the target lies in its range.
                if (middle < target && target <= last) {
                    low = mid + 1;
                } else {
                    high = mid - 1;
                }
            }
        }
        return false;
    }
};
