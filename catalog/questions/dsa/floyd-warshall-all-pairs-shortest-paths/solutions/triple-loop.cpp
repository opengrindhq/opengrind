#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> allPairsDistances(vector<vector<int>>& matrix) {
        const int INF = 1000000000;
        int n = matrix.size();
        vector<vector<int>> dist(n, vector<int>(n, INF));
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (i == j) dist[i][j] = 0;
                else if (matrix[i][j] != -1) dist[i][j] = matrix[i][j];
            }
        }
        // Let each town take a turn as a stop; after its turn, every trip using only the earlier stops is final.
        for (int k = 0; k < n; k++) {
            for (int i = 0; i < n; i++) {
                if (dist[i][k] == INF) continue;
                for (int j = 0; j < n; j++) {
                    if (dist[i][k] + dist[k][j] < dist[i][j]) {
                        dist[i][j] = dist[i][k] + dist[k][j];
                    }
                }
            }
        }
        for (auto& row : dist) {
            for (int& d : row) {
                if (d == INF) d = -1;
            }
        }
        return dist;
    }
};
