#include <array>
#include <queue>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestPathAllKeys(vector<string>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        int startR = 0, startC = 0, keyCount = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                char ch = grid[r][c];
                if (ch == '@') {
                    startR = r;
                    startC = c;
                } else if (ch >= 'a' && ch <= 'z') {
                    keyCount++;
                }
            }
        }
        int everything = (1 << keyCount) - 1;
        // seen[r][c][held]: the cell was reached while holding exactly the keys in held, one bit each.
        vector<vector<vector<char>>> seen(rows, vector<vector<char>>(cols, vector<char>(1 << keyCount, 0)));
        queue<array<int, 4>> q;  // row, column, keys held, steps
        seen[startR][startC][0] = 1;
        q.push({startR, startC, 0, 0});
        int dr[4] = {1, -1, 0, 0};
        int dc[4] = {0, 0, 1, -1};
        while (!q.empty()) {
            array<int, 4> cur = q.front();
            q.pop();
            int r = cur[0], c = cur[1], held = cur[2], steps = cur[3];
            int arrive = steps + 1;  // the steps to any cell next to this one
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                char ch = grid[nr][nc];
                if (ch == '#') continue;
                int now = held;
                if (ch >= 'a' && ch <= 'z') {
                    now |= 1 << (ch - 'a');
                } else if (ch >= 'A' && ch <= 'Z' && !((held >> (ch - 'A')) & 1)) {
                    continue;
                }
                if (now == everything) return arrive;
                if (!seen[nr][nc][now]) {
                    seen[nr][nc][now] = 1;
                    q.push({nr, nc, now, arrive});
                }
            }
        }
        return -1;
    }
};
