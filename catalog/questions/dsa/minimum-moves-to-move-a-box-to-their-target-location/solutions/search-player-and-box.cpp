#include <array>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minPushBox(vector<vector<char>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        array<int, 2> start{}, box{}, target{};
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 'S') start = {r, c};
                else if (grid[r][c] == 'B') box = {r, c};
                else if (grid[r][c] == 'T') target = {r, c};
            }
        auto isOpen = [&](int r, int c) { return r >= 0 && r < rows && c >= 0 && c < cols && grid[r][c] != '#'; };
        // fewest[boxR][boxC][r][c]: the pushes made when the box and the player first stand on those two cells, or -1.
        vector<vector<vector<vector<int>>>> fewest(
            rows, vector<vector<vector<int>>>(cols, vector<vector<int>>(rows, vector<int>(cols, -1))));
        const int dr[4] = {-1, 1, 0, 0}, dc[4] = {0, 0, -1, 1};
        // A state is the box's cell and the player's cell. Walking keeps the level, a push starts the next one.
        vector<array<int, 4>> level = {{box[0], box[1], start[0], start[1]}};
        int pushes = 0;
        while (!level.empty()) {
            vector<array<int, 4>> upcoming;
            for (size_t i = 0; i < level.size(); i++) {   // level grows as the player walks
                auto [boxR, boxC, r, c] = level[i];
                if (fewest[boxR][boxC][r][c] >= 0) continue;
                fewest[boxR][boxC][r][c] = pushes;
                if (boxR == target[0] && boxC == target[1]) return pushes;
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (isOpen(nr, nc) && !(nr == boxR && nc == boxC) && fewest[boxR][boxC][nr][nc] < 0)
                        level.push_back({boxR, boxC, nr, nc});
                }
                if (abs(boxR - r) + abs(boxC - c) == 1) {   // the player can step into the box
                    int slideR = 2 * boxR - r, slideC = 2 * boxC - c;   // the cell on the far side of the box
                    if (isOpen(slideR, slideC)) upcoming.push_back({slideR, slideC, boxR, boxC});
                }
            }
            level.swap(upcoming);
            pushes++;
        }
        return -1;
    }
};
