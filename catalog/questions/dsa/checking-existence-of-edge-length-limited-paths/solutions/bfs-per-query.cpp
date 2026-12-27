#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> distanceLimitedPathsExist(int n, vector<vector<int>>& edgeList, vector<vector<int>>& queries) {
        vector<vector<pair<int, int>>> graph(n);
        for (auto& e : edgeList) {
            int u = e[0], v = e[1], dist = e[2];
            graph[u].push_back({v, dist});
            graph[v].push_back({u, dist});
        }
        vector<bool> answer;
        for (auto& query : queries) {
            int p = query[0], q = query[1], limit = query[2];
            vector<bool> seen(n, false);
            seen[p] = true;
            queue<int> waiting;
            waiting.push(p);
            bool found = false;
            while (!waiting.empty()) {
                int node = waiting.front();
                waiting.pop();
                if (node == q) {
                    found = true;
                    break;
                }
                for (auto& [nxt, dist] : graph[node]) {
                    if (dist < limit && !seen[nxt]) {
                        seen[nxt] = true;
                        waiting.push(nxt);
                    }
                }
            }
            answer.push_back(found);
        }
        return answer;
    }
};
