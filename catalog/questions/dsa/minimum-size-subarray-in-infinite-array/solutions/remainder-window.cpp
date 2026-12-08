#include <vector>
using namespace std;

class Solution {
public:
    int minSizeSubarray(vector<int>& nums, int target) {
        long long n = nums.size();
        long long total = 0;
        for (int x : nums) total += x;
        long long full = target / total;
        long long rest = target % total;
        if (rest == 0) return (int)(full * n);
        long long best = -1;
        long long window = 0;
        long long left = 0;
        for (long long right = 0; right < 2 * n; right++) {
            window += nums[right % n];
            while (window > rest) {
                window -= nums[left % n];
                left++;
            }
            if (window == rest) {
                long long length = right - left + 1;
                if (best < 0 || length < best) best = length;
            }
        }
        return best < 0 ? -1 : (int)(full * n + best);
    }
};
