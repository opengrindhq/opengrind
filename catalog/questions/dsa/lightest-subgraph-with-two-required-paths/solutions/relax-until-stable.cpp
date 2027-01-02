#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

const long long INF = 1LL << 62;

class Solution {
    static vector<long long> settle(int n, const vector<vector<int>>& edges, int start, bool backwards) {
        vector<long long> dist(n, INF);
        dist[start] = 0;
        bool changed = true;
        while (changed) {
            changed = false;
            for (const auto& e : edges) {
                int u = e[0], v = e[1];
                if (backwards) swap(u, v);
                if (dist[u] + e[2] < dist[v]) {
                    dist[v] = dist[u] + e[2];
                    changed = true;
                }
            }
        }
        return dist;
    }

public:
    long long minimumWeight(int n, vector<vector<int>>& edges, int src1, int src2, int dest) {
        vector<long long> fromSrc1 = settle(n, edges, src1, false);
        vector<long long> fromSrc2 = settle(n, edges, src2, false);
        vector<long long> toDest = settle(n, edges, dest, true);
        long long best = INF;
        for (int v = 0; v < n; v++)
            if (fromSrc1[v] < INF && fromSrc2[v] < INF && toDest[v] < INF) {
                long long total = fromSrc1[v] + fromSrc2[v] + toDest[v];
                best = min(best, total);
            }
        return best < INF ? best : -1;
    }
};
