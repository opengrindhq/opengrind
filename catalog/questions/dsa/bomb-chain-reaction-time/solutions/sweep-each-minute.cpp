#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int detonationTime(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<int>> state = grid;
        int dr[] = {-1, 1, 0, 0};
        int dc[] = {0, 0, -1, 1};
        int minute = 0;
        while (true) {
            // Collect first, so a bomb set off in this minute waits for the next one.
            vector<pair<int, int>> exploding;
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (state[r][c] == 2) exploding.push_back({r, c});
            if (exploding.empty()) break;
            minute++;
            for (auto& bomb : exploding) {
                int r = bomb.first, c = bomb.second;
                state[r][c] = 3;
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && state[nr][nc] == 1)
                        state[nr][nc] = 2;
                }
            }
        }
        for (auto& row : state)
            for (int cell : row)
                if (cell == 1) return -1;
        return minute;
    }
};
