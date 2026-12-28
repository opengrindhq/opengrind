#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, long long k) {
        long long total = 0, runSum = 0;
        int left = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            runSum += nums[right];
            int length = right - left + 1;
            long long score = runSum * length;
            // A longer run from `left` scores even more, so this start is finished: move past it.
            while (score >= k) {
                runSum -= nums[left];
                left++;
                length--;
                score = runSum * length;
            }
            // Every start from `left` to `right` gives a run scoring below k.
            total += length;
        }
        return total;
    }
};
