#include <vector>
using namespace std;

class Solution {
public:
    int combinationSum4(vector<int>& nums, int target) {
        int total = count(nums, target);
        return total;
    }

private:
    // The number of sequences that add up to `remaining`.
    int count(const vector<int>& nums, int remaining) {
        if (remaining == 0) {
            int whole = 1;  // nothing left to add: one whole sequence
            return whole;
        }
        int ways = 0;
        for (int x : nums) {
            if (x <= remaining) ways += count(nums, remaining - x);  // x goes first, the rest makes what is left
        }
        return ways;
    }
};
