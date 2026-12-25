#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDistanceAfterQueries(int n, vector<vector<int>>& queries) {
        // After each query, recompute the distance between every pair of cities from scratch.
        const int unreachable = n + 1;
        vector<vector<bool>> roads(n, vector<bool>(n, false));
        for (int i = 0; i + 1 < n; i++) {
            roads[i][i + 1] = true;
        }
        vector<int> answer;
        for (auto& query : queries) {
            int u = query[0], v = query[1];
            roads[u][v] = true;
            vector<vector<int>> dist(n, vector<int>(n, unreachable));
            for (int a = 0; a < n; a++) {
                for (int b = 0; b < n; b++) {
                    if (a == b) dist[a][b] = 0;
                    else if (roads[a][b]) dist[a][b] = 1;
                }
            }
            for (int middle = 0; middle < n; middle++) {
                for (int a = 0; a < n; a++) {
                    for (int b = 0; b < n; b++) {
                        if (dist[a][middle] + dist[middle][b] < dist[a][b]) {
                            dist[a][b] = dist[a][middle] + dist[middle][b];
                        }
                    }
                }
            }
            answer.push_back(dist[0][n - 1]);
        }
        return answer;
    }
};
