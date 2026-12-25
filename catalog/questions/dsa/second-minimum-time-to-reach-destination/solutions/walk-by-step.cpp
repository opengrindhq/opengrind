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
        // Intersections reachable with exactly k roads, for k = 0, 1, 2, ... until two road counts reach n.
        vector<char> reachable(n + 1, 0);
        reachable[1] = 1;
        vector<int> counts;
        int k = 0;
        while (counts.size() < 2) {
            if (reachable[n]) counts.push_back(k);
            vector<char> next(n + 1, 0);
            for (int u = 1; u <= n; u++) {
                if (!reachable[u]) continue;
                for (int v : adj[u]) next[v] = 1;
            }
            reachable = next;
            k++;
        }
        // The lights depend only on how many roads have been crossed, so walk that many roads.
        long long t = 0;
        for (int road = 1; road <= counts[1]; road++) {
            long long phase = t / change;
            long long leave = phase % 2 == 0 ? t : (phase + 1) * change;  // an odd phase is red: wait for green
            t = leave + time;
        }
        return (int)t;
    }
};
