#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumSubarraySum(vector<int>& nums, int k) {
        long long best = 0;
        for (int start = 0; start + k <= (int)nums.size(); start++) {
            unordered_set<int> run;
            long long total = 0;
            for (int i = start; i < start + k; i++) {
                run.insert(nums[i]);
                total += nums[i];
            }
            int different = (int)run.size();
            if (different == k) best = max(best, total);
        }
        return best;
    }
};
