#include <unordered_map>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int longestSubarrayWithSum(vector<int>& nums, int k) {
        unordered_map<long long, int> firstSeen;
        firstSeen[0] = -1;
        long long total = 0;
        int best = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            total += nums[i];
            auto it = firstSeen.find(total - k);
            if (it != firstSeen.end()) best = max(best, i - it->second);
            firstSeen.emplace(total, i);
        }
        return best;
    }
};
