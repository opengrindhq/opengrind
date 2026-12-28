#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> findXSum(vector<int>& nums, int k, int x) {
        int n = nums.size();
        vector<long long> result;
        for (int start = 0; start + k <= n; start++) {
            unordered_map<int, int> counts;
            for (int i = start; i < start + k; i++) counts[nums[i]]++;
            // Highest count first; on equal counts, the bigger value first.
            vector<pair<int, int>> ranked;
            for (auto& [value, count] : counts) ranked.push_back({count, value});
            sort(ranked.rbegin(), ranked.rend());
            long long total = 0;
            for (int r = 0; r < x && r < (int)ranked.size(); r++) {
                total += (long long)ranked[r].first * ranked[r].second;
            }
            result.push_back(total);
        }
        return result;
    }
};
