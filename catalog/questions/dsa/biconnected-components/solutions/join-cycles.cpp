#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countBiconnected(int n, vector<vector<int>>& edges) {
        vector<vector<pair<int, int>>> adj(n + 1);
        vector<int> group;  // group[i]: the component edge i is in so far
        int count = 0;
        for (int e = 0; e < (int)edges.size(); e++) {
            int u = edges[e][0], v = edges[e][1];
            vector<int> path = findPath(adj, v, u);  // the edges on a way from v to u, empty if there is none
            set<int> joined;
            for (int i : path) joined.insert(group[i]);
            for (int i = 0; !joined.empty() && i < e; i++) {
                if (joined.count(group[i])) group[i] = e;
            }
            group.push_back(e);
            count += 1 - (int)joined.size();
            adj[u].push_back({v, e});
            adj[v].push_back({u, e});
        }
        return count;
    }

private:
    vector<int> findPath(const vector<vector<pair<int, int>>>& adj, int start, int goal) {
        vector<pair<int, int>> came(adj.size(), {-1, -1});  // the node and the edge we reached each node by
        came[start] = {0, -1};
        vector<int> queue = {start};
        for (size_t k = 0; k < queue.size(); k++) {  // queue grows as it is read
            int here = queue[k];
            for (auto& [to, e] : adj[here]) {
                if (came[to].first == -1) {
                    came[to] = {here, e};
                    queue.push_back(to);
                }
            }
        }
        vector<int> path;
        if (came[goal].first != -1) {
            while (goal != start) {
                path.push_back(came[goal].second);
                goal = came[goal].first;
            }
        }
        return path;
    }
};
