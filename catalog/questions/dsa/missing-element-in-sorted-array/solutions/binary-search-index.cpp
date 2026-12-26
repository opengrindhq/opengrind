#include <vector>
using namespace std;

class Solution {
public:
    int missingElement(vector<int>& nums, int k) {
        // Find the first position with at least k missing numbers on the way to it.
        int lo = 0, hi = (int)nums.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            // From nums[0] up to value there are value - nums[0] steps, and mid of them land on list values.
            int value = nums[mid];
            int missing = value - nums[0] - mid;
            if (missing >= k) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        // Above nums[0] and up to the answer there are k missing numbers and passed list values.
        int passed = lo - 1;
        int answer = nums[0] + k + passed;
        return answer;
    }
};
