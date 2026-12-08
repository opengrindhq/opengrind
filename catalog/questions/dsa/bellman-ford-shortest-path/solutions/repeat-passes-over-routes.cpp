#include <vector>
using namespace std;

const int INF = 1000000000;

class Solution {
    static bool onePass(vector<vector<int>>& edges, vector<int>& dist) {
        bool changed = false;
        for (auto& e : edges) {
            if (dist[e[0]] != INF && dist[e[0]] + e[2] < dist[e[1]]) {
                dist[e[1]] = dist[e[0]] + e[2];
                changed = true;
            }
        }
        return changed;
    }

public:
    vector<int> shortestDistances(int vertexCount, vector<vector<int>>& edges, int source) {
        // Starting every city at 0 is like a free route into each one. If costs still fall after
        // vertexCount passes, some loop of routes is negative.
        vector<int> probe(vertexCount, 0);
        bool negativeLoop = true;
        for (int i = 0; i < vertexCount; i++) {
            if (!onePass(edges, probe)) {
                negativeLoop = false;
                break;
            }
        }
        if (negativeLoop) return {-1};

        vector<int> dist(vertexCount, INF);
        dist[source] = 0;
        for (int i = 0; i < vertexCount - 1; i++) {
            if (!onePass(edges, dist)) break;
        }
        return dist;
    }
};
