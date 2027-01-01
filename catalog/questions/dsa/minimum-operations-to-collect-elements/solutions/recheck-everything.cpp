#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int k) {
        vector<int> collected;
        int ops = 0;
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            collected.push_back(nums[i]);
            ops++;
            // Start over: look through the whole collection for every value from 1 to k.
            vector<int> missing;
            for (int wanted = 1; wanted <= k; wanted++) {
                if (find(collected.begin(), collected.end(), wanted) == collected.end()) {
                    missing.push_back(wanted);
                }
            }
            if (missing.empty()) {
                return ops;
            }
        }
        return ops;
    }
};
