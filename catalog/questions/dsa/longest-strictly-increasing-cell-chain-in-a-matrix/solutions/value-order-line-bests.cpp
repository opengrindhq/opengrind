#include <algorithm>
#include <array>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int maxIncreasingCells(vector<vector<int>>& mat) {
        int rows = mat.size(), cols = mat[0].size();
        vector<array<int, 3>> cells;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) cells.push_back({mat[r][c], r, c});
        }
        sort(cells.begin(), cells.end(), greater<array<int, 3>>());
        vector<int> rowBest(rows, 0), colBest(cols, 0);
        int answer = 0;
        size_t i = 0;
        while (i < cells.size()) {
            size_t j = i;
            while (j < cells.size() && cells[j][0] == cells[i][0]) j++;
            vector<int> lengths;
            for (size_t k = i; k < j; k++) {
                int r = cells[k][1], c = cells[k][2];
                int bestNext = max(rowBest[r], colBest[c]);
                int length = 1 + bestNext;
                lengths.push_back(length);
                answer = max(answer, length);
            }
            for (size_t k = i; k < j; k++) {
                int r = cells[k][1], c = cells[k][2], found = lengths[k - i];
                rowBest[r] = max(rowBest[r], found);
                colBest[c] = max(colBest[c], found);
            }
            i = j;
        }
        return answer;
    }
};
