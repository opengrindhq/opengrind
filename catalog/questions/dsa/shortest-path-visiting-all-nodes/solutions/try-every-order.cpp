#include <algorithm>
#include <climits>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestPathLength(vector<vector<int>>& graph) {
        int n = graph.size();
        const int inf = 1000;  // more than any real distance, and safe to add to itself
        // Shortest distance between every pair of nodes, found by Floyd-Warshall.
        vector<vector<int>> dist(n, vector<int>(n, inf));
        for (int i = 0; i < n; i++) {
            dist[i][i] = 0;
            for (int j : graph[i]) dist[i][j] = 1;
        }
        for (int k = 0; k < n; k++)
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    dist[i][j] = min(dist[i][j], dist[i][k] + dist[k][j]);
        // Try every order of first visits; the walk between consecutive nodes follows shortest paths.
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        int best = INT_MAX;
        do {
            int total = 0;
            for (int i = 0; i + 1 < n; i++) total += dist[order[i]][order[i + 1]];
            best = min(best, total);
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};
