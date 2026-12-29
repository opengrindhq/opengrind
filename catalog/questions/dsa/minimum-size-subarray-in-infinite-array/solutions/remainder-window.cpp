#include <vector>
using namespace std;

class Solution {
public:
    int minSizeSubarray(vector<int>& nums, int target) {
        int n = nums.size();
        long long total = 0;
        for (int value : nums) total += value;
        int full = target / total;
        int rest = target % total;
        if (rest == 0) return full * n;
        vector<int> doubled(nums);
        doubled.insert(doubled.end(), nums.begin(), nums.end());
        int best = -1;
        int left = 0;
        long long window = 0;
        for (int right = 0; right < 2 * n; right++) {
            window += doubled[right];
            while (window > rest) {
                window -= doubled[left];
                left++;
            }
            if (window == rest) {
                int length = right - left + 1;
                if (best == -1 || length < best) best = length;
            }
        }
        return best == -1 ? -1 : full * n + best;
    }
};
