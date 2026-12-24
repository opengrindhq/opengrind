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
        for (int j = 0; j < n; ++j) {
            unordered_map<int, int>& here = runs[j];
            for (int i = 0; i < j; ++i) {
                int step = nums[j] - nums[i];
                auto found = runs[i].find(step);
                int before = found == runs[i].end() ? 1 : found->second;  // no run at i: nums[i] alone counts 1
                int length = before + 1;
                int& kept = here[step];  // 0 when the step is new here
                kept = max(kept, length);
                best = max(best, kept);
            }
        }
        return best;
    }
};
