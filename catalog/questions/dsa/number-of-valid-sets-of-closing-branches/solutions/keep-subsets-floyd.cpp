#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfSets(int n, int maxDistance, vector<vector<int>>& roads) {
        const long long INF = 1000000000000000000LL;
        vector<vector<long long>> base = roadTable(n, roads, INF);
        int count = 0;
        for (int keep = 0; keep < (1 << n); keep++) {
            // Bit i of keep is set when branch i stays open.
            vector<int> nodes;
            for (int i = 0; i < n; i++)
                if (keep >> i & 1) nodes.push_back(i);
            vector<vector<long long>> dist = base;
            // Let each open branch in turn be a stop, and keep any shorter way it gives.
            for (int k : nodes)
                for (int i : nodes)
                    for (int j : nodes)
                        if (dist[i][k] + dist[k][j] < dist[i][j]) {
                            long long through = dist[i][k] + dist[k][j];
                            dist[i][j] = through;
                        }
            long long farthest = 0;
            for (int i : nodes)
                for (int j : nodes) farthest = max(farthest, dist[i][j]);
            if (farthest <= maxDistance) count++;
        }
        return count;
    }

private:
    // The shortest road between each pair, both ways: 0 to itself, INF where no road joins them.
    vector<vector<long long>> roadTable(int n, vector<vector<int>>& roads, long long INF) {
        vector<vector<long long>> base(n, vector<long long>(n, INF));
        for (int i = 0; i < n; i++) base[i][i] = 0;
        for (auto& r : roads) {
            int u = r[0], v = r[1], w = r[2];
            if (w < base[u][v]) {
                base[u][v] = w;
                base[v][u] = w;
            }
        }
        return base;
    }
};
