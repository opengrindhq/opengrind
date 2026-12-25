#include <vector>
using namespace std;

class Solution {
public:
    int countNegatives(vector<vector<int>>& grid) {
        int cols = grid[0].size();
        int total = 0;
        for (const auto& row : grid) {
            int count = 0;  // negatives in this row
            for (int col = 0; col < cols; col++) {
                if (row[col] < 0) {
                    count++;
                }
            }
            total += count;
        }
        return total;
    }
};
