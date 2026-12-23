#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimizeArrayValue(vector<int>& nums) {
        long long low = 0, high = *max_element(nums.begin(), nums.end());
        while (low < high) {
            long long mid = (low + high) / 2;
            long long total = 0;
            bool fits = true;
            for (int size = 1; size <= (int)nums.size(); size++) {
                total += nums[size - 1];
                long long room = mid * size;  // the most the first `size` values may hold between them
                if (total > room) {
                    fits = false;
                    break;
                }
            }
            if (fits) {
                high = mid;  // mid fits, so every higher target does too; mid may still be the lowest
            } else {
                low = mid + 1;  // mid is too low, so every lower target is too
            }
        }
        return (int)low;
    }
};
