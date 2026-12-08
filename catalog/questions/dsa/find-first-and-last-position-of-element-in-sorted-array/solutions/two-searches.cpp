#include <vector>
using namespace std;

class Solution {
public:
    vector<int> searchRange(vector<int>& nums, int target) {
        int size = nums.size();
        auto firstAtLeast = [&](int x) {
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = lo + (hi - lo) / 2;
                if (nums[mid] < x) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        };
        int start = firstAtLeast(target);
        if (start == size || nums[start] != target) {
            return {-1, -1};
        }
        return {start, firstAtLeast(target + 1) - 1};
    }
};
