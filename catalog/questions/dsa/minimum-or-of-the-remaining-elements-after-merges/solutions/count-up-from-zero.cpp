#include <vector>
using namespace std;

class Solution {
public:
    int minOrAfterOperations(vector<int>& nums, int k) {
        int top = (1 << 30) - 1;
        for (int target = 0; target <= top; target++) {
            int needed = mergesNeeded(nums, target);
            if (needed <= k) return target;
        }
        return top;
    }

private:
    // Fewest merges that leave every value using only the target's bits.
    int mergesNeeded(const vector<int>& nums, int target) {
        int n = nums.size();
        int merges = 0;
        int start = 0;  // where the open piece begins
        int cur = -1;   // AND of the open piece; nothing joined yet, so all bits set
        for (int i = 0; i < n; i++) {
            int joined = cur & nums[i];
            int extra = joined & ~target;  // bits the target does not allow
            if (extra == 0) {
                merges += i - start;  // this piece becomes one value
                start = i + 1;
                cur = -1;
            } else {
                cur = joined;
            }
        }
        // Values still open at the end join the piece before them, one merge each.
        int stillOpen = n - start;
        int total = merges + stillOpen;
        return total;
    }
};
