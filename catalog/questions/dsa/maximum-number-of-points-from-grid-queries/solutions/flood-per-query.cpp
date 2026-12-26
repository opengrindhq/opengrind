#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxPoints(vector<vector<int>>& grid, vector<int>& queries) {
        int rows = grid.size(), cols = grid[0].size();
        int dr[] = {-1, 1, 0, 0};
        int dc[] = {0, 0, -1, 1};
        vector<int> answer;
        for (int limit : queries) {
            if (grid[0][0] >= limit) {
                answer.push_back(0);
                continue;
            }
            vector<vector<bool>> seen(rows, vector<bool>(cols, false));
            seen[0][0] = true;
            queue<pair<int, int>> queue;
            queue.push({0, 0});
            int count = 0;
            while (!queue.empty()) {
                auto [r, c] = queue.front();
                queue.pop();
                count++;
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && grid[nr][nc] < limit) {
                        seen[nr][nc] = true;
                        queue.push({nr, nc});
                    }
                }
            }
            answer.push_back(count);
        }
        return answer;
    }
};
