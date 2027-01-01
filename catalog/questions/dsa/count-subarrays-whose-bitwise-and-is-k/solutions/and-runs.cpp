#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, int k) {
        long long total = 0;
        // (AND value, how many subarrays ending here give it), nearest start first.
        vector<pair<int, int>> runs;
        for (int x : nums) {
            vector<pair<int, int>> joined;
            joined.push_back({x, 1});
            for (auto& [value, count] : runs) joined.push_back({value & x, count});

            vector<pair<int, int>> merged;
            int found = 0;
            for (auto& [value, count] : joined) {
                if (!merged.empty() && merged.back().first == value) merged.back().second += count;
                else merged.push_back({value, count});
                if (value == k) found += count;
            }
            runs = merged;
            total += found;
        }
        return total;
    }
};
