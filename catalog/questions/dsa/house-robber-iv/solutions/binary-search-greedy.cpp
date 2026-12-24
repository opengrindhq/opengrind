#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCapability(vector<int>& nums, int k) {
        int n = (int)nums.size();
        int low = *min_element(nums.begin(), nums.end());
        int high = *max_element(nums.begin(), nums.end());
        while (low < high) {
            int mid = low + (high - low) / 2;
            // Rob the leftmost house within the limit, then skip its neighbour.
            int count = 0;
            int i = 0;
            while (i < n) {
                int amount = nums[i];
                if (amount <= mid) {
                    count++;
                    i += 2;
                } else {
                    i++;
                }
            }
            if (count >= k) {
                high = mid;  // every bigger limit works too; mid may still be the smallest
            } else {
                low = mid + 1;  // mid is too small, so every smaller limit is too
            }
        }
        return low;
    }
};
