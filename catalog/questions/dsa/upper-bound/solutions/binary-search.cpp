#include <vector>
using namespace std;

class Solution {
public:
    int upperBound(vector<int>& nums, int x) {
        int low = 0, high = (int)nums.size();
        while (low < high) {
            int mid = low + (high - low) / 2;
            if (nums[mid] > x) high = mid;
            else low = mid + 1;
        }
        return low;
    }
};
