#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDistances(int vertices, vector<vector<int>>& edges, vector<vector<int>>& queries) {
        const long long INF = 1e18;
        int n = vertices;
        vector<vector<long long>> dist(n + 1, vector<long long>(n + 1, INF));
        for (int i = 1; i <= n; i++) dist[i][i] = 0;
        for (auto& e : edges) {
            int u = e[0], v = e[1];
            long long w = e[2];
            if (w < dist[u][v]) {
                dist[u][v] = w;
                dist[v][u] = w;
            }
        }
        for (int k = 1; k <= n; k++)
            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    if (dist[i][k] + dist[k][j] < dist[i][j])
                        dist[i][j] = dist[i][k] + dist[k][j];
        vector<int> answers;
        for (auto& q : queries) {
            long long d = dist[q[0]][q[1]];
            answers.push_back(d < INF ? (int)d : -1);
        }
        return answers;
    }
};
