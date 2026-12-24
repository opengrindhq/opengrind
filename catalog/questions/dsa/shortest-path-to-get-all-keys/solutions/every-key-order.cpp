#include <algorithm>
#include <map>
#include <queue>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestPathAllKeys(vector<string>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        pair<int, int> start;
        map<char, pair<int, int>> keyCells;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                char ch = grid[r][c];
                if (ch == '@') {
                    start = {r, c};
                } else if (ch >= 'a' && ch <= 'z') {
                    keyCells[ch] = {r, c};
                }
            }
        }
        string order;
        for (auto& entry : keyCells) order += entry.first;
        int best = -1;
        // Try every order of picking up the keys; walk to each key in turn with a plain search.
        do {
            pair<int, int> here = start;
            string held;
            int total = 0;
            for (char key : order) {
                int steps = walk(grid, here, keyCells[key], held);
                if (steps == -1) {
                    total = -1;
                    break;
                }
                total += steps;
                held += key;
                here = keyCells[key];
            }
            if (total != -1 && (best == -1 || total < best)) best = total;
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }

private:
    // Fewest steps from source to target, passing only locks whose keys are in held; -1 when there is no way.
    int walk(vector<string>& grid, pair<int, int> source, pair<int, int> target, const string& held) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<int>> dist(rows, vector<int>(cols, -1));
        dist[source.first][source.second] = 0;
        queue<pair<int, int>> q;
        q.push(source);
        int dr[4] = {1, -1, 0, 0};
        int dc[4] = {0, 0, 1, -1};
        while (!q.empty()) {
            auto [r, c] = q.front();
            q.pop();
            if (r == target.first && c == target.second) return dist[r][c];
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                char ch = grid[nr][nc];
                if (ch == '#') continue;
                if (ch >= 'A' && ch <= 'Z' && held.find(ch - 'A' + 'a') == string::npos) continue;
                if (dist[nr][nc] == -1) {
                    dist[nr][nc] = dist[r][c] + 1;
                    q.push({nr, nc});
                }
            }
        }
        return -1;
    }
};
