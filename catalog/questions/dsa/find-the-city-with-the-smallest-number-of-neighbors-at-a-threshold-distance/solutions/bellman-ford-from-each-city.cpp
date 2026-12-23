#include <vector>
using namespace std;

class Solution {
public:
    int findTheCity(int n, vector<vector<int>>& edges, int distanceThreshold) {
        const int INF = 1000000000;
        int bestCity = -1, bestCount = n;
        for (int src = 0; src < n; src++) {
            vector<int> dist(n, INF);
            dist[src] = 0;
            // Relax every road, n - 1 rounds, so every shortest trip from src is found.
            for (int pass = 0; pass < n - 1; pass++)
                for (auto& e : edges) {
                    int a = e[0], b = e[1], w = e[2];
                    if (dist[a] + w < dist[b]) dist[b] = dist[a] + w;
                    if (dist[b] + w < dist[a]) dist[a] = dist[b] + w;
                }
            vector<int> close;
            for (int j = 0; j < n; j++)
                if (j != src && dist[j] <= distanceThreshold) close.push_back(j);
            int count = (int)close.size();
            if (count <= bestCount) {
                bestCity = src;
                bestCount = count;
            }
        }
        return bestCity;
    }
};
