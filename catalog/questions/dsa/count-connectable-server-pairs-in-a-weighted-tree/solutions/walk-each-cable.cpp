#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countPairsOfConnectableServers(vector<vector<int>>& edges, int signalSpeed) {
        int n = (int)edges.size() + 1;
        // adj[v] holds (neighbor, cable length) pairs.
        vector<vector<pair<int, long long>>> adj(n);
        for (const vector<int>& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            adj[e[1]].push_back({e[0], e[2]});
        }
        vector<int> answer(n, 0);
        for (int center = 0; center < n; center++) {
            long long total = 0, squares = 0;
            for (const pair<int, long long>& cable : adj[center]) {
                // Servers behind this cable whose distance from the center is a multiple of the signal speed.
                long long group = 0;
                // Each walk item: server, the server it came from, and its distance from the center.
                vector<vector<long long>> stack;
                stack.push_back({cable.first, center, cable.second});
                while (!stack.empty()) {
                    vector<long long> item = stack.back();
                    stack.pop_back();
                    int v = (int)item[0], parent = (int)item[1];
                    long long dist = item[2];
                    long long rest = dist % signalSpeed;
                    if (rest == 0) group++;
                    for (const pair<int, long long>& next : adj[v]) {
                        if (next.first != parent) {
                            stack.push_back({next.first, v, dist + next.second});
                        }
                    }
                }
                total += group;
                squares += group * group;
            }
            answer[center] = (int)((total * total - squares) / 2);
        }
        return answer;
    }
};
