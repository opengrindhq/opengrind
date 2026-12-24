#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int trapRainWater(vector<vector<int>>& heightMap) {
        int rows = heightMap.size(), cols = heightMap[0].size();
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        priority_queue<tuple<int, int, int>, vector<tuple<int, int, int>>, greater<tuple<int, int, int>>> heap;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (r == 0 || r == rows - 1 || c == 0 || c == cols - 1) {
                    heap.push(make_tuple(heightMap[r][c], r, c));
                    seen[r][c] = true;
                }
            }
        }

        int dr[4] = {1, -1, 0, 0};
        int dc[4] = {0, 0, 1, -1};
        long long total = 0;
        while (!heap.empty()) {
            tuple<int, int, int> top = heap.top();
            heap.pop();
            int level = get<0>(top), r = get<1>(top), c = get<2>(top);
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || seen[nr][nc]) continue;
                seen[nr][nc] = true;
                int h = heightMap[nr][nc];
                int surface = max(level, h);  // the water level here, or the bare cell's own height
                int water = surface - h;
                total += water;
                tuple<int, int, int> reached = make_tuple(surface, nr, nc);
                heap.push(reached);
            }
        }
        return (int)total;
    }
};
