#include <vector>
using namespace std;

class Solution {
public:
    int combinationSum4(vector<int>& nums, int target) {
        // ways[t] counts the sequences that add up to t. The empty sequence is the one way to make 0.
        // A total that can't lead to the target may have a huge count. Unsigned, it wraps safely and is never used.
        vector<unsigned long long> ways(target + 1, 0);
        ways[0] = 1;
        for (int total = 1; total <= target; total++) {
            unsigned long long count = 0;
            for (int x : nums) {
                if (x <= total) count += ways[total - x];  // x goes first, the rest makes total - x
            }
            ways[total] = count;
        }
        return (int)ways[target];
    }
};
