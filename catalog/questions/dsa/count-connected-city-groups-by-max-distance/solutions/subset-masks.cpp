#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countConnectedGroups(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n + 1);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // dist[a][b] is the number of roads between cities a and b. Row 0 and column 0 are unused.
        vector<vector<int>> dist(n + 1, vector<int>(n + 1, -1));
        for (int start = 1; start <= n; start++) {
            queue<int> q;
            dist[start][start] = 0;
            q.push(start);
            while (!q.empty()) {
                int x = q.front();
                q.pop();
                for (int y : adj[x]) {
                    if (dist[start][y] < 0) {
                        dist[start][y] = dist[start][x] + 1;
                        q.push(y);
                    }
                }
            }
        }
        vector<int> answer(n - 1, 0);
        for (int mask = 1; mask < (1 << n); mask++) {
            // Bit city - 1 of mask is set when the city is in the group.
            vector<int> group;
            for (int city = 1; city <= n; city++) {
                if ((mask >> (city - 1)) & 1) group.push_back(city);
            }
            int size = group.size();
            if (size < 2) continue;
            int inside = 0;
            for (auto& e : edges) {
                if (((mask >> (e[0] - 1)) & 1) && ((mask >> (e[1] - 1)) & 1)) inside++;
            }
            // The roads form no loop, so each road inside the group joins two of its pieces.
            int pieces = size - inside;
            if (pieces != 1) continue;
            int spread = 0;
            for (int a : group) {
                for (int b : group) spread = max(spread, dist[a][b]);
            }
            answer[spread - 1]++;
        }
        return answer;
    }
};
