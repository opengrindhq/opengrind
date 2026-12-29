#include <algorithm>
#include <climits>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumSeconds(vector<int>& nums) {
        int n = nums.size();
        unordered_map<int, vector<int>> positions;
        for (int i = 0; i < n; i++) {
            positions[nums[i]].push_back(i);
        }
        int best = INT_MAX;
        for (const auto& entry : positions) {
            const vector<int>& where = entry.second;
            // The stretch across the join: from the last copy round to the first, whose slot counts as n further on.
            int left = where.back();
            int right = where[0] + n;
            int gap = right - left;
            int widest = gap;
            // The stretches between neighbouring copies.
            for (size_t k = 1; k < where.size(); k++) {
                left = where[k - 1];
                right = where[k];
                gap = right - left;
                widest = max(widest, gap);
            }
            // The widest stretch fills from both ends, so its slowest slot waits half the steps, rounded down.
            int seconds = widest / 2;
            best = min(best, seconds);
        }
        return best;
    }
};
