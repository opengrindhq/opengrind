#include <algorithm>
#include <array>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> allCellsDistOrder(int rows, int cols, int rCenter, int cCenter) {
        vector<array<int, 3>> cells;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int distance = abs(r - rCenter) + abs(c - cCenter);
                cells.push_back({distance, r, c});
            }
        }
        sort(cells.begin(), cells.end());  // nearest first; cells at the same distance stay in row order
        vector<vector<int>> answer;
        for (const auto& [distance, r, c] : cells) {
            answer.push_back({r, c});
        }
        return answer;
    }
};
