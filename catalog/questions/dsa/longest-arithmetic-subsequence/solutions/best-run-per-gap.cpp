#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestArithSeqLength(vector<int>& nums) {
        int n = nums.size();
        int best = 2;  // any two numbers form a run
        // runs[i] maps each step to the longest run that ends at position i with that step.
        vector<unordered_map<int, int>> runs(n);
        for (int j = 1; j < n; ++j) {
            for (int i = 0; i < j; ++i) {
                int step = nums[j] - nums[i];
                auto found = runs[i].find(step);
                int length = (found == runs[i].end() ? 1 : found->second) + 1;
                int& slot = runs[j][step];
                slot = max(slot, length);
                best = max(best, slot);
            }
        }
        return best;
    }
};
