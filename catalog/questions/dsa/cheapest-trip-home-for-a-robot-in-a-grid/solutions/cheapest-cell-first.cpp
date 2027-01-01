#include <climits>
#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int cheapestTripHome(vector<int>& startPos, vector<int>& homePos, vector<int>& rowCosts, vector<int>& colCosts) {
        int rows = rowCosts.size(), cols = colCosts.size();
        const int INF = INT_MAX;
        // best[r][c] is the cheapest known cost to reach that cell.
        vector<vector<int>> best(rows, vector<int>(cols, INF));
        best[startPos[0]][startPos[1]] = 0;
        int dr[4] = {-1, 1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        // Each entry is cost, row, column. The smallest cost comes out first.
        priority_queue<vector<int>, vector<vector<int>>, greater<vector<int>>> heap;
        heap.push({0, startPos[0], startPos[1]});
        while (!heap.empty()) {
            vector<int> top = heap.top();
            heap.pop();
            int cost = top[0], r = top[1], c = top[2];
            if (r == homePos[0] && c == homePos[1]) return cost;
            // An older, dearer entry for a cell that was already taken.
            if (cost > best[r][c]) continue;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                // A move up or down pays for the row it enters. A move left or right pays for the column.
                int price = nc == c ? rowCosts[nr] : colCosts[nc];
                int reach = cost + price;
                if (reach < best[nr][nc]) {
                    best[nr][nc] = reach;
                    heap.push({reach, nr, nc});
                }
            }
        }
        return -1;
    }
};
