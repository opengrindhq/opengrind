#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int deleteGreatestValue(vector<vector<int>>& grid) {
        vector<vector<int>> rows = grid;
        for (auto& row : rows) {
            sort(row.begin(), row.end());
        }
        int n = rows[0].size();
        int total = 0;
        for (int j = n - 1; j >= 0; j--) {
            int best = 0;
            for (auto& row : rows) {
                best = max(best, row[j]);
            }
            total += best;
        }
        return total;
    }
};
