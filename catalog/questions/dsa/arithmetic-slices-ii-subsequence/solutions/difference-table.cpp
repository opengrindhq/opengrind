#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfArithmeticSlices(vector<int>& nums) {
        int n = nums.size();
        // ways[i] maps each step to how many runs of two or more values end at position i with that step.
        vector<unordered_map<long long, long long>> ways(n);
        long long total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                long long step = (long long)nums[i] - nums[j];  // can need more than 32 bits
                auto found = ways[j].find(step);
                long long extend = found == ways[j].end() ? 0 : found->second;  // runs ending at j that nums[i] can join
                total += extend;  // each now has three or more values
                long long& kept = ways[i][step];  // 0 when the step is new here
                long long count = kept + extend + 1;  // the 1 is the pair (j, i), a new run of two
                kept = count;
            }
        }
        return (int)total;
    }
};
