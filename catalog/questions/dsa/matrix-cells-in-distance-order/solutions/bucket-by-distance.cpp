#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> allCellsDistOrder(int rows, int cols, int rCenter, int cCenter) {
        // The largest possible distance is corner to corner: rows - 1 plus cols - 1 steps.
        vector<vector<vector<int>>> buckets(rows + cols - 1);
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int rowGap = abs(r - rCenter);
                int colGap = abs(c - cCenter);
                int distance = rowGap + colGap;
                buckets[distance].push_back({r, c});
            }
        }
        vector<vector<int>> answer;
        for (auto& bucket : buckets) {
            for (auto& cell : bucket) {
                answer.push_back(cell);
            }
        }
        return answer;
    }
};
