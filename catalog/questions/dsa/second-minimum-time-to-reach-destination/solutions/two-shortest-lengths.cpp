#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int secondMinimum(int n, vector<vector<int>>& edges, int time, int change) {
        vector<vector<int>> adj(n + 1);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // Fewest roads to each intersection, and the next larger road count that also reaches it.
        vector<int> first(n + 1, -1), second(n + 1, -1);
        queue<pair<int, int>> q;
        first[1] = 0;
        q.push({1, 0});
        while (!q.empty()) {
            int u = q.front().first, d = q.front().second;
            q.pop();
            for (int v : adj[u]) {
                int nd = d + 1;
                if (first[v] == -1) {
                    first[v] = nd;
                    q.push({v, nd});
                } else if (second[v] == -1 && nd > first[v]) {
                    second[v] = nd;
                    q.push({v, nd});
                }
            }
        }
        // The lights depend only on how many roads have been crossed, so walk that many roads.
        long long t = 0;
        for (int road = 1; road <= second[n]; road++) {
            long long phase = t / change;
            long long leave = phase % 2 == 0 ? t : (phase + 1) * change;  // an odd phase is red: wait for green
            t = leave + time;
        }
        return (int)t;
    }
};
