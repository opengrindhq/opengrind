#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxSubarraySumCircular(vector<int>& nums) {
        int n = nums.size();
        int best = nums[0];
        for (int start = 0; start < n; start++) {
            int total = 0;
            int fromHere = nums[start];  // the largest total of a run from this start
            for (int length = 0; length < n; length++) {
                int end = (start + length) % n;  // past the last number, carry on at the first
                total += nums[end];
                fromHere = max(fromHere, total);
            }
            best = max(best, fromHere);
        }
        return best;
    }
};
