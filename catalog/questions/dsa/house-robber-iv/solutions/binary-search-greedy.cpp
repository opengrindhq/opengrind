#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCapability(vector<int>& nums, int k) {
        int n = (int)nums.size();
        auto canRob = [&](int limit) {
            int count = 0;
            int i = 0;
            while (i < n) {
                if (nums[i] <= limit) {
                    count++;
                    i += 2;
                } else {
                    i++;
                }
            }
            return count >= k;
        };
        int low = *min_element(nums.begin(), nums.end());
        int high = *max_element(nums.begin(), nums.end());
        while (low < high) {
            int mid = low + (high - low) / 2;
            if (canRob(mid)) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return low;
    }
};
