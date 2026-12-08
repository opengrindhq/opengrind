#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countConnectedGroups(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0] - 1].push_back(e[1] - 1);
            adj[e[1] - 1].push_back(e[0] - 1);
        }
        // dist[a][b] is the number of roads between cities a and b.
        vector<vector<int>> dist(n, vector<int>(n, -1));
        for (int s = 0; s < n; s++) {
            queue<int> q;
            dist[s][s] = 0;
            q.push(s);
            while (!q.empty()) {
                int x = q.front();
                q.pop();
                for (int y : adj[x]) {
                    if (dist[s][y] < 0) {
                        dist[s][y] = dist[s][x] + 1;
                        q.push(y);
                    }
                }
            }
        }
        vector<int> answer(n - 1, 0);
        for (int mask = 1; mask < (1 << n); mask++) {
            vector<int> members;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) members.push_back(i);
            }
            int size = members.size();
            if (size < 2) continue;
            // A group of cities is connected in a tree exactly when it keeps size - 1 roads.
            int inside = 0;
            for (auto& e : edges) {
                if (((mask >> (e[0] - 1)) & 1) && ((mask >> (e[1] - 1)) & 1)) inside++;
            }
            if (inside != size - 1) continue;
            int spread = 0;
            for (int a : members) {
                for (int b : members) spread = max(spread, dist[a][b]);
            }
            answer[spread - 1]++;
        }
        return answer;
    }
};
