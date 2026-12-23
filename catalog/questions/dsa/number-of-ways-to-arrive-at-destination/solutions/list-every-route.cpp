#include <limits>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    int n;
    vector<vector<pair<int, int>>> adj;
    vector<bool> visited;
    long long best;
    long long ways;

    void walk(int node, long long time) {
        if (node == n - 1) {
            long long total = time;  // the minutes this whole route takes
            if (total < best) {
                best = total;
                ways = 1;
            } else if (total == best) {
                ways++;
            }
            return;
        }
        for (auto &edge : adj[node]) {
            int nxt = edge.first;
            int t = edge.second;
            if (!visited[nxt]) {
                visited[nxt] = true;
                walk(nxt, time + t);
                visited[nxt] = false;
            }
        }
    }

public:
    int countPaths(int n, vector<vector<int>>& roads) {
        const long long MOD = 1000000007LL;
        const long long INF = numeric_limits<long long>::max();
        this->n = n;
        adj.assign(n, {});
        for (auto &road : roads) {
            adj[road[0]].push_back({road[1], road[2]});
            adj[road[1]].push_back({road[0], road[2]});
        }
        best = INF;
        ways = 0;
        visited.assign(n, false);
        visited[0] = true;
        walk(0, 0);
        return (int)(ways % MOD);
    }
};
