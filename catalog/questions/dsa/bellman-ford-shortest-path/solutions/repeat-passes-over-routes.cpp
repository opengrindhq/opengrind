#include <vector>
using namespace std;

const int INF = 1000000000;

class Solution {
    // Costs are long long because a negative loop can push them below what an int holds.
    static bool onePass(vector<vector<int>>& edges, vector<long long>& cost) {
        bool changed = false;
        for (auto& e : edges) {
            int u = e[0], v = e[1], w = e[2];
            if (cost[u] != INF && cost[u] + w < cost[v]) {
                cost[v] = cost[u] + w;
                changed = true;
            }
        }
        return changed;
    }

public:
    vector<int> shortestDistances(int vertexCount, vector<vector<int>>& edges, int source) {
        // Starting every city at 0 is like a free route into each one. If costs still fall in
        // pass number vertexCount, some loop of routes is negative.
        vector<long long> probe(vertexCount, 0);
        bool negativeLoop = true;
        for (int i = 0; i < vertexCount; i++) {
            if (!onePass(edges, probe)) {
                negativeLoop = false;
                break;
            }
        }
        if (negativeLoop) return {-1};

        vector<long long> dist(vertexCount, INF);
        dist[source] = 0;
        for (int i = 0; i < vertexCount - 1; i++) {
            if (!onePass(edges, dist)) break;
        }
        return vector<int>(dist.begin(), dist.end());
    }
};
