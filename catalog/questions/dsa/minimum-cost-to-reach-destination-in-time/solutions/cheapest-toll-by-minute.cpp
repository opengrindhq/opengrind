#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minCost(int maxTime, vector<vector<int>>& edges, vector<int>& passingFees) {
        const int unreached = -1;
        int n = passingFees.size();
        // best[t][c]: the least toll paid so far to stand in city c after exactly t minutes.
        vector<vector<int>> best(maxTime + 1, vector<int>(n, unreached));
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            adj[e[1]].push_back({e[0], e[2]});
        }
        best[0][0] = passingFees[0];
        for (int now = 0; now <= maxTime; now++) {
            for (int city = 0; city < n; city++) {
                int paid = best[now][city];
                if (paid == unreached) continue;
                for (auto [nxt, t] : adj[city]) {
                    int arrive = now + t;
                    if (arrive > maxTime) continue;
                    int toll = paid + passingFees[nxt];
                    int& slot = best[arrive][nxt];
                    if (slot == unreached || toll < slot) slot = toll;
                }
            }
        }
        int answer = -1;
        for (int t = 0; t <= maxTime; t++) {
            int here = best[t][n - 1];
            if (here != unreached && (answer == -1 || here < answer)) answer = here;
        }
        return answer;
    }
};
