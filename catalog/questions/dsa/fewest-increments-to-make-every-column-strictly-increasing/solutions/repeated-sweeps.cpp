#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<vector<int>>& grid) {
        vector<vector<int>> cells = grid;
        int total = 0;
        while (true) {
            int raised = 0;  // cells this sweep adds 1 to
            for (int row = 1; row < (int)cells.size(); row++) {
                for (int col = 0; col < (int)cells[0].size(); col++) {
                    if (cells[row][col] <= cells[row - 1][col]) {
                        cells[row][col]++;
                        raised++;
                    }
                }
            }
            total += raised;
            if (raised == 0) return total;
        }
    }
};
