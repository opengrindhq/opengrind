#include <vector>
using namespace std;

class Solution {
public:
    int combinationSum4(vector<int>& nums, int target) {
        // ways[t] counts the sequences that add up to t.
        vector<long long> ways(target + 1, 0);
        ways[0] = 1;
        for (int total = 1; total <= target; total++) {
            for (int x : nums) {
                if (x <= total) ways[total] += ways[total - x];
            }
        }
        return (int)ways[target];
    }
};
