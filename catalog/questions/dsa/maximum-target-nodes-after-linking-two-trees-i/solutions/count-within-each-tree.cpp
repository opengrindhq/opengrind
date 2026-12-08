#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxTargetNodes(vector<vector<int>>& edges1, vector<vector<int>>& edges2, int k) {
        vector<int> first = reachCounts(edges1, k);
        int best = 0;
        if (k > 0) {
            vector<int> second = reachCounts(edges2, k - 1);
            best = *max_element(second.begin(), second.end());
        }
        for (int& count : first) {
            count += best;
        }
        return first;
    }

private:
    static vector<int> reachCounts(vector<vector<int>>& edges, int limit) {
        int size = (int)edges.size() + 1;
        vector<vector<int>> graph(size);
        for (auto& e : edges) {
            graph[e[0]].push_back(e[1]);
            graph[e[1]].push_back(e[0]);
        }
        vector<int> counts(size, 0);
        for (int source = 0; source < size; source++) {
            vector<int> dist(size, -1);
            vector<int> order{source};
            dist[source] = 0;
            for (size_t head = 0; head < order.size(); head++) {
                int node = order[head];
                if (dist[node] == limit) {
                    continue;
                }
                for (int nxt : graph[node]) {
                    if (dist[nxt] < 0) {
                        dist[nxt] = dist[node] + 1;
                        order.push_back(nxt);
                    }
                }
            }
            counts[source] = (int)order.size();
        }
        return counts;
    }
};
