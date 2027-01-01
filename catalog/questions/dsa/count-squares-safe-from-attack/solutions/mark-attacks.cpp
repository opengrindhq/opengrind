#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countSafeSquares(int n, vector<vector<int>>& knights, vector<vector<int>>& rooks, vector<vector<int>>& bishops, vector<vector<int>>& queens) {
        vector<vector<bool>> blocked(n, vector<bool>(n, false));
        vector<vector<vector<int>>*> groups = {&knights, &rooks, &bishops, &queens};
        for (auto* group : groups) {
            for (auto& p : *group) blocked[p[0]][p[1]] = true;
        }
        vector<vector<bool>> attacked(n, vector<bool>(n, false));
        vector<vector<int>> knightSteps = {{1, 2}, {2, 1}, {2, -1}, {1, -2}, {-1, -2}, {-2, -1}, {-2, 1}, {-1, 2}};
        for (auto& p : knights) {
            for (auto& s : knightSteps) {
                int nr = p[0] + s[0], nc = p[1] + s[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n) attacked[nr][nc] = true;
            }
        }
        vector<vector<int>> straight = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        vector<vector<int>> diagonal = {{1, 1}, {1, -1}, {-1, 1}, {-1, -1}};
        vector<vector<int>> all = straight;
        all.insert(all.end(), diagonal.begin(), diagonal.end());
        vector<pair<vector<vector<int>>*, vector<vector<int>>*>> sliders = {{&rooks, &straight}, {&bishops, &diagonal}, {&queens, &all}};
        for (auto& slider : sliders) {
            for (auto& p : *slider.first) {
                for (auto& d : *slider.second) {
                    vector<pair<int, int>> line;  // the squares attacked along this line
                    int nr = p[0] + d[0], nc = p[1] + d[1];
                    while (nr >= 0 && nr < n && nc >= 0 && nc < n && !blocked[nr][nc]) {
                        line.push_back({nr, nc});
                        attacked[nr][nc] = true;
                        nr += d[0];
                        nc += d[1];
                    }
                }
            }
        }
        int count = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (!blocked[r][c] && !attacked[r][c]) count++;
            }
        }
        return count;
    }
};
