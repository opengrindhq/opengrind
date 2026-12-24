#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int equalPairs(vector<vector<int>>& grid) {
        int n = grid.size();
        // Each row, as a vector, is a key; rowCounts[key] counts the rows holding that key.
        map<vector<int>, int> rowCounts;
        for (const auto& key : grid) {
            rowCounts[key]++;
        }
        int count = 0;
        for (int c = 0; c < n; c++) {
            vector<int> column(n);
            for (int k = 0; k < n; k++) {
                column[k] = grid[k][c];
            }
            auto it = rowCounts.find(column);
            int found = it == rowCounts.end() ? 0 : it->second; // the rows equal to this column
            count += found;
        }
        return count;
    }
};
