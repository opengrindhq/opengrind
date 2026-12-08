#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, int k) {
        long long total = 0;
        // (AND value, subarrays ending here with that AND), nearest start first.
        vector<pair<int, long long>> runs;
        for (int x : nums) {
            vector<pair<int, long long>> updated;
            updated.push_back({x, 1});
            for (size_t i = 0; i < runs.size(); i++) {
                int joined = runs[i].first & x;
                if (updated.back().first == joined) updated.back().second += runs[i].second;
                else updated.push_back({joined, runs[i].second});
            }
            runs = updated;
            for (size_t i = 0; i < runs.size(); i++) {
                if (runs[i].first == k) total += runs[i].second;
            }
        }
        return total;
    }
};
