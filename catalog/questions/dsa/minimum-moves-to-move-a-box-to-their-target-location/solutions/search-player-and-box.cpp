#include <vector>
using namespace std;

class Solution {
public:
    int minPushBox(vector<vector<char>>& grid) {
        int rows = grid.size(), cols = grid[0].size(), cells = rows * cols;
        vector<bool> open(cells, false);
        int start = 0, box = 0, target = 0;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++) {
                int i = r * cols + c;
                char ch = grid[r][c];
                open[i] = ch != '#';
                if (ch == 'S') start = i;
                else if (ch == 'B') box = i;
                else if (ch == 'T') target = i;
            }
        int dr[4] = {-1, 1, 0, 0}, dc[4] = {0, 0, -1, 1};
        vector<vector<int>> beside(cells, vector<int>(4, -1));
        for (int i = 0; i < cells; i++)
            for (int k = 0; k < 4; k++) {
                int r = i / cols + dr[k], c = i % cols + dc[k];
                if (r >= 0 && r < rows && c >= 0 && c < cols) beside[i][k] = r * cols + c;
            }
        vector<bool> seen((size_t)cells * cells, false);
        vector<int> level = {box * cells + start};
        int pushes = 0;
        while (!level.empty()) {
            vector<int> upcoming;
            for (size_t i = 0; i < level.size(); i++) {
                int s = level[i];
                if (seen[s]) continue;
                seen[s] = true;
                int b = s / cells, p = s % cells;
                if (b == target) return pushes;
                for (int k = 0; k < 4; k++) {
                    int q = beside[p][k];
                    if (q < 0 || !open[q]) continue;
                    if (q != b) {
                        level.push_back(b * cells + q);
                    } else {
                        int nb = beside[b][k];
                        if (nb >= 0 && open[nb]) upcoming.push_back(nb * cells + b);
                    }
                }
            }
            level.swap(upcoming);
            pushes++;
        }
        return -1;
    }
};
