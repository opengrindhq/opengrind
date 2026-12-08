#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestAlternatingPaths(int n, vector<vector<int>>& redEdges, vector<vector<int>>& blueEdges) {
        // out[c][v]: the nodes reached from v by an edge of color c (0 red, 1 blue)
        vector<vector<vector<int>>> out(2, vector<vector<int>>(n));
        for (auto& e : redEdges) out[0][e[0]].push_back(e[1]);
        for (auto& e : blueEdges) out[1][e[0]].push_back(e[1]);
        // dist[c][v]: fewest edges to reach v when the next edge must have color c
        vector<vector<int>> dist(2, vector<int>(n, -1));
        queue<pair<int, int>> q;
        for (int c = 0; c < 2; c++) {
            dist[c][0] = 0;
            q.push({0, c});
        }
        while (!q.empty()) {
            int v = q.front().first, need = q.front().second;
            q.pop();
            int other = 1 - need;
            for (int w : out[need][v]) {
                if (dist[other][w] == -1) {
                    dist[other][w] = dist[need][v] + 1;
                    q.push({w, other});
                }
            }
        }
        vector<int> answer(n, -1);
        for (int x = 0; x < n; x++) {
            for (int c = 0; c < 2; c++) {
                if (dist[c][x] != -1 && (answer[x] == -1 || dist[c][x] < answer[x])) answer[x] = dist[c][x];
            }
        }
        return answer;
    }
};
