#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void rotateMatrixKTimes(vector<vector<int>>& matrix, int k) {
        int m = matrix.size(), n = matrix[0].size();
        for (int t = 0; t < min(m, n) / 2; t++) {
            int top = t, bottom = m - 1 - t, left = t, right = n - 1 - t;
            vector<pair<int, int>> cells;
            for (int j = left; j <= right; j++) cells.push_back({top, j});
            for (int i = top + 1; i <= bottom; i++) cells.push_back({i, right});
            for (int j = right - 1; j >= left; j--) cells.push_back({bottom, j});
            for (int i = bottom - 1; i > top; i--) cells.push_back({i, left});
            int size = cells.size();
            int shift = k % size;
            vector<int> vals;
            for (auto &c : cells) vals.push_back(matrix[c.first][c.second]);
            for (int q = 0; q < size; q++) {
                matrix[cells[q].first][cells[q].second] = vals[(q - shift + size) % size];
            }
        }
    }
};
