#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minClimbingAbility(vector<vector<char>>& grid, int startRow, int startCol, int endRow, int endCol) {
        int rows = grid.size(), cols = grid[0].size();

        // Marks the cells the climber can get to with ability k. It stops once it takes the end.
        auto reach = [&](int k) {
            vector<vector<bool>> reached(rows, vector<bool>(cols, false));
            queue<pair<int, int>> waiting;
            auto visit = [&](int nr, int nc) {
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) return;
                if (grid[nr][nc] != '.' || reached[nr][nc]) return;
                reached[nr][nc] = true;
                waiting.push({nr, nc});
            };
            visit(startRow, startCol);
            while (!waiting.empty()) {
                auto [r, c] = waiting.front();
                waiting.pop();
                if (r == endRow && c == endCol) break;
                visit(r + 1, c);
                visit(r - 1, c);
                visit(r, c + 1);
                visit(r, c - 1);
                // A jump of 1 is the step up, so jumps land from row r - 2 up to row top.
                int top = max(r - k, 0);
                for (int nr = top; nr < r - 1; nr++) visit(nr, c);
            }
            return reached;
        };

        // No jump in this grid can be longer than rows - 1. If that fails, every ability does.
        auto reached = reach(rows - 1);
        if (!reached[endRow][endCol]) return -1;
        int low = 0, high = rows - 1;
        while (low < high) {
            int mid = (low + high) / 2;
            reached = reach(mid);
            bool works = reached[endRow][endCol];
            if (works) high = mid;  // every larger ability works too
            else low = mid + 1;     // every smaller ability fails too
        }
        return low;
    }
};
