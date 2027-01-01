#include <algorithm>
#include <cmath>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> constructGridLayout(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        auto bfs = [&](int start) {
            vector<int> dist(n, -1);
            dist[start] = 0;
            queue<int> q;
            q.push(start);
            while (!q.empty()) {
                int x = q.front();
                q.pop();
                for (int y : adj[x]) {
                    if (dist[y] < 0) {
                        dist[y] = dist[x] + 1;
                        q.push(y);
                    }
                }
            }
            return dist;
        };

        int end = -1;
        for (int v = 0; v < n && end < 0; v++)
            if (adj[v].size() == 1) end = v;
        if (end >= 0) {
            vector<int> line;
            int prev = -1, cur = end;
            while (true) {
                line.push_back(cur);
                int next = -1;
                for (int w : adj[cur])
                    if (w != prev) {
                        next = w;
                        break;
                    }
                if (next < 0) break;
                prev = cur;
                cur = next;
            }
            return {line};
        }

        int corner = -1;
        for (int v = 0; v < n && corner < 0; v++)
            if (adj[v].size() == 2) corner = v;
        vector<int> distA = bfs(corner);
        int farthest = *max_element(distA.begin(), distA.end());
        long long total = farthest + 2;
        long long diff = llround(sqrt((double)(total * total - 4LL * n)));
        int cols = (int)((total + diff) / 2);
        int rows = n / cols;
        int other = -1;
        for (int v = 0; v < n && other < 0; v++)
            if (adj[v].size() == 2 && distA[v] == cols - 1) other = v;
        vector<int> distB = bfs(other);
        vector<vector<int>> grid(rows, vector<int>(cols, 0));
        for (int v = 0; v < n; v++) {
            int col = (distA[v] - distB[v] + cols - 1) / 2;
            int row = distA[v] - col;
            grid[row][col] = v;
        }
        return grid;
    }
};
