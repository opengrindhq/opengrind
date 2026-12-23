#include <vector>
using namespace std;

class Solution {
    static const int INF = 1000000000;

    // The table before any stops: 0 to itself, a road's length both ways, INF for the rest.
    vector<vector<int>> roadLengths(int n, vector<vector<int>>& edges) {
        vector<vector<int>> table(n, vector<int>(n, 0));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if (i != j) table[i][j] = INF;
        for (auto& e : edges) table[e[0]][e[1]] = table[e[1]][e[0]] = e[2];
        return table;
    }

public:
    int findTheCity(int n, vector<vector<int>>& edges, int distanceThreshold) {
        vector<vector<int>> dist = roadLengths(n, edges);
        // Let each city in turn be a stop, and keep any shorter trip it gives.
        for (int k = 0; k < n; k++)
            for (int i = 0; i < n; i++) {
                if (dist[i][k] == INF) continue;
                for (int j = 0; j < n; j++) {
                    int through = dist[i][k] + dist[k][j];
                    if (through < dist[i][j]) dist[i][j] = through;
                }
            }
        int bestCity = -1, bestCount = n;
        for (int i = 0; i < n; i++) {
            vector<int> close;
            for (int j = 0; j < n; j++)
                if (j != i && dist[i][j] <= distanceThreshold) close.push_back(j);
            int count = (int)close.size();
            if (count <= bestCount) {
                bestCity = i;
                bestCount = count;
            }
        }
        return bestCity;
    }
};
