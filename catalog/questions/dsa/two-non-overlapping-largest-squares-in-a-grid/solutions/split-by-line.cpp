#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int splitBest(const vector<vector<int>>& ending, const vector<vector<int>>& starting) {
        int lines = ending.size();
        // before[cut]: the largest square inside the first `cut` lines.
        vector<int> before(lines + 1, 0);
        for (int line = 1; line <= lines; line++)
            before[line] = max(before[line - 1], *max_element(ending[line - 1].begin(), ending[line - 1].end()));
        // after[cut]: the largest square inside the other lines.
        vector<int> after(lines + 1, 0);
        for (int line = lines - 1; line >= 0; line--)
            after[line] = max(after[line + 1], *max_element(starting[line].begin(), starting[line].end()));
        int best = 0;
        for (int cut = 1; cut < lines; cut++) {
            int sideBefore = before[cut];
            int sideAfter = after[cut];
            int pair = min(sideBefore, sideAfter);
            best = max(best, pair);
        }
        return best;
    }

    vector<vector<int>> transpose(const vector<vector<int>>& table) {
        vector<vector<int>> turned(table[0].size(), vector<int>(table.size()));
        for (size_t r = 0; r < table.size(); r++)
            for (size_t c = 0; c < table[0].size(); c++) turned[c][r] = table[r][c];
        return turned;
    }

    int largestSquarePair(vector<vector<bool>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        // ends[r][c]: side of the largest usable square whose bottom-right cell is (r, c).
        vector<vector<int>> ends(rows, vector<int>(cols, 0));
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (grid[r][c]) {
                    int smallest = 0;
                    if (r > 0 && c > 0) {
                        int up = ends[r - 1][c];
                        int left = ends[r][c - 1];
                        int upLeft = ends[r - 1][c - 1];
                        smallest = min(up, min(left, upLeft));
                    }
                    ends[r][c] = smallest + 1;
                }
        // starts[i][j]: the same, for the square whose top-left cell is (i, j).
        vector<vector<int>> starts(rows, vector<int>(cols, 0));
        for (int i = rows - 1; i >= 0; i--)
            for (int j = cols - 1; j >= 0; j--)
                if (grid[i][j]) {
                    starts[i][j] = 1;
                    if (i + 1 < rows && j + 1 < cols)
                        starts[i][j] += min(starts[i + 1][j], min(starts[i][j + 1], starts[i + 1][j + 1]));
                }
        int byRows = splitBest(ends, starts);
        int byCols = splitBest(transpose(ends), transpose(starts));
        return max(byRows, byCols);
    }
};
