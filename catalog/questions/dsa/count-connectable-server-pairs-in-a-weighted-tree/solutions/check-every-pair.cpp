#include <algorithm>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    // The cables on the way from server v back to the center.
    set<pair<int, int>> route(int v, const vector<int>& parent) {
        set<pair<int, int>> cables;
        while (parent[v] != -1) {
            cables.insert({min(v, parent[v]), max(v, parent[v])});
            v = parent[v];
        }
        return cables;
    }

    bool shareNoCable(const set<pair<int, int>>& a, const set<pair<int, int>>& b) {
        for (const pair<int, int>& cable : a) {
            if (b.count(cable)) return false;
        }
        return true;
    }

public:
    vector<int> countPairsOfConnectableServers(vector<vector<int>>& edges, int signalSpeed) {
        int n = (int)edges.size() + 1;
        vector<vector<pair<int, int>>> adj(n);
        for (const vector<int>& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            adj[e[1]].push_back({e[0], e[2]});
        }
        vector<int> answer;
        for (int center = 0; center < n; center++) {
            // Walk the tree from the center to learn each server's distance and the route back to the center.
            vector<int> parent(n, -1);
            vector<long long> dist(n, 0);
            vector<int> order = {center};
            for (size_t k = 0; k < order.size(); k++) {
                int v = order[k];
                for (const pair<int, int>& next : adj[v]) {
                    if (next.first != parent[v]) {
                        parent[next.first] = v;
                        dist[next.first] = dist[v] + next.second;
                        order.push_back(next.first);
                    }
                }
            }
            vector<int> good;
            for (int v = 0; v < n; v++) {
                if (v != center && dist[v] % signalSpeed == 0) good.push_back(v);
            }
            int count = 0;
            for (size_t i = 0; i < good.size(); i++) {
                for (size_t j = i + 1; j < good.size(); j++) {
                    if (shareNoCable(route(good[i], parent), route(good[j], parent))) count++;
                }
            }
            answer.push_back(count);
        }
        return answer;
    }
};
