#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSum(vector<vector<int>>& grid, vector<int>& limits, int k) {
        vector<int> offers;
        for (size_t i = 0; i < grid.size(); i++) {
            vector<int> row = grid[i];
            sort(row.rbegin(), row.rend());
            for (int j = 0; j < limits[i]; j++) offers.push_back(row[j]);
        }
        sort(offers.rbegin(), offers.rend());
        long long total = 0;
        for (int j = 0; j < k; j++) total += offers[j];
        return total;
    }
};
