#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void rotateMatrixKTimes(vector<vector<int>>& matrix, int k) {
        int m = matrix.size(), n = matrix[0].size();
        for (int turn = 1; turn <= k; turn++) {
            for (int ring = 0; ring < min(m, n) / 2; ring++) {
                int top = ring, bottom = m - 1 - ring, left = ring, right = n - 1 - ring;
                vector<pair<int, int>> cells;
                for (int j = left; j <= right; j++) cells.push_back({top, j});
                for (int i = top + 1; i <= bottom; i++) cells.push_back({i, right});
                for (int j = right - 1; j >= left; j--) cells.push_back({bottom, j});
                for (int i = bottom - 1; i > top; i--) cells.push_back({i, left});
                int size = cells.size();
                vector<int> vals;
                for (auto [i, j] : cells) vals.push_back(matrix[i][j]);
                for (int q = 0; q < size; q++) {
                    auto [i, j] = cells[q];
                    matrix[i][j] = vals[(q - 1 + size) % size];
                }
            }
        }
    }
};
