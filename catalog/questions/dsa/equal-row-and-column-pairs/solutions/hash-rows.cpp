#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int equalPairs(vector<vector<int>>& grid) {
        int n = grid.size();
        // Each row, as a vector, is a key; rowCounts[key] counts the rows holding that key.
        map<vector<int>, int> rowCounts;
        for (const auto& row : grid) {
            rowCounts[row]++;
        }
        int count = 0;
        for (int c = 0; c < n; c++) {
            vector<int> column(n);
            for (int k = 0; k < n; k++) {
                column[k] = grid[k][c];
            }
            auto it = rowCounts.find(column);
            if (it != rowCounts.end()) {
                count += it->second;
            }
        }
        return count;
    }
};
