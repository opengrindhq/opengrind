#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarrayWithSum(vector<int>& nums, int k) {
        unordered_map<long long, int> first;  // each running total, with the first position it appeared at
        first[0] = -1;
        long long total = 0;
        int best = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            total += nums[i];
            long long need = total - k;  // the total just before a run that ends here and sums to k
            auto it = first.find(need);
            int before = it == first.end() ? i : it->second;  // not seen: i itself, so the length is 0
            int length = i - before;
            best = max(best, length);
            first.emplace(total, i);  // keep the first position, never a later one
        }
        return best;
    }
};
