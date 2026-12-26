#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> subarrayWithGivenSum(vector<int>& nums, long long target) {
        // Each running total, with the position where a run right after it starts.
        unordered_map<long long, int> firstStart;
        firstStart[0] = 0;
        long long total = 0;
        for (int end = 0; end < (int)nums.size(); end++) {
            total += nums[end];
            long long need = total - target;  // the total just before a run that ends here and adds up to target
            auto it = firstStart.find(need);
            // Look up before storing this total, so the run found is never empty.
            if (it != firstStart.end()) {
                int start = it->second;
                return {start, end};
            }
            int after = end + 1;  // where a run right after this total starts
            firstStart.emplace(total, after);
        }
        return {-1, -1};
    }
};
