#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> subarrayWithGivenSum(vector<int>& nums, long long target) {
        // Maps a running total to the first position where it appears; position k means the first k values.
        unordered_map<long long, int> firstSeen;
        firstSeen[0] = 0;
        long long total = 0;
        for (int end = 0; end < (int)nums.size(); end++) {
            total += nums[end];
            // Look up before storing this total, so the run found is never empty.
            auto it = firstSeen.find(total - target);
            if (it != firstSeen.end()) {
                return {it->second, end};
            }
            firstSeen.emplace(total, end + 1);
        }
        return {-1, -1};
    }
};
