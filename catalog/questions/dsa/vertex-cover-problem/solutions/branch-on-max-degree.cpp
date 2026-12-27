#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumVertexCover(int n, vector<vector<int>>& edges) {
        this->n = n;
        adj.assign(n + 1, 0);
        for (auto& e : edges) {
            adj[e[0]] |= 1LL << e[1];
            adj[e[1]] |= 1LL << e[0];
        }
        return solve((1LL << (n + 1)) - 2);
    }

private:
    int n = 0;
    vector<long long> adj;  // bit u of adj[v] is 1 when an edge joins u and v

    vector<int> nodesIn(long long mask) {
        vector<int> nodes;
        for (int v = 1; v <= n; v++) if (mask >> v & 1) nodes.push_back(v);
        return nodes;
    }

    // The fewest nodes that cover every edge with both ends in mask.
    int solve(long long mask) {
        vector<int> left = nodesIn(mask);
        int busiest = 0, most = 0;
        for (int v : left) {
            long long ends = adj[v] & mask;
            int count = __builtin_popcountll(ends);
            if (count == 1) {
                // A node with one edge left: its neighbour is always in some smallest cover.
                vector<int> take = nodesIn(ends);
                return (int)take.size() + solve(mask & ~ends);
            }
            if (count > most) { busiest = v; most = count; }
        }
        if (most == 0) return 0;
        long long rest = mask & ~(1LL << busiest);
        vector<int> take = {busiest};
        int ifIn = (int)take.size() + solve(rest);
        long long ends = adj[busiest] & mask;
        take = nodesIn(ends);
        int ifOut = (int)take.size() + solve(rest & ~ends);
        int fewest = min(ifIn, ifOut);
        return fewest;
    }
};
