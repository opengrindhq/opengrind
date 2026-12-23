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
                int value = nums[mid];
                if (value < x) lo = mid + 1;  // mid and everything before it are below x
                else hi = mid;  // mid and everything after it are at least x
            }
            return lo;
        };
        int start = firstAtLeast(target);
        if (start == size || nums[start] != target) {
            return {-1, -1};
        }
        int end = firstAtLeast(target + 1) - 1;
        return {start, end};
    }
};
