#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumValueSum(vector<int>& nums, int k, vector<vector<int>>& edges) {
        long long best = 0;
        for (long long chosen = 0; chosen < (1LL << edges.size()); chosen++) {
            // Bit i of chosen says whether edge i is used.
            vector<vector<int>> used;
            for (size_t i = 0; i < edges.size(); i++) {
                if (chosen >> i & 1) used.push_back(edges[i]);
            }
            vector<int> values = nums;
            for (auto& edge : used) {
                values[edge[0]] ^= k;
                values[edge[1]] ^= k;
            }
            long long total = 0;
            for (int value : values) total += value;
            best = max(best, total);
        }
        return best;
    }
};
