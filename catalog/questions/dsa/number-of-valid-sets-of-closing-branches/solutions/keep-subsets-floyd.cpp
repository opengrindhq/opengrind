#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfSets(int n, int maxDistance, vector<vector<int>>& roads) {
        const long long INF = 1000000000000000000LL;
        vector<vector<long long>> base(n, vector<long long>(n, INF));
        for (int i = 0; i < n; i++) base[i][i] = 0;
        for (auto& r : roads) {
            int u = r[0], v = r[1];
            if (r[2] < base[u][v]) {
                base[u][v] = r[2];
                base[v][u] = r[2];
            }
        }
        int count = 0;
        for (int keep = 0; keep < (1 << n); keep++) {
            vector<int> nodes;
            for (int i = 0; i < n; i++)
                if (keep >> i & 1) nodes.push_back(i);
            vector<vector<long long>> dist = base;
            for (int k : nodes)
                for (int i : nodes)
                    for (int j : nodes)
                        if (dist[i][k] + dist[k][j] < dist[i][j]) dist[i][j] = dist[i][k] + dist[k][j];
            bool ok = true;
            for (int i : nodes)
                for (int j : nodes)
                    if (dist[i][j] > maxDistance) ok = false;
            if (ok) count++;
        }
        return count;
    }
};
