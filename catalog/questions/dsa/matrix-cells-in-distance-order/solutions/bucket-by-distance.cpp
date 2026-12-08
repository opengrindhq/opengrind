#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> allCellsDistOrder(int rows, int cols, int rCenter, int cCenter) {
        vector<vector<vector<int>>> buckets(rows + cols - 1);
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int distance = abs(r - rCenter) + abs(c - cCenter);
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
