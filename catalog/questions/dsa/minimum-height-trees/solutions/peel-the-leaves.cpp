#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findMinHeightTrees(int n, vector<vector<int>>& edges) {
        if (n <= 2) {
            vector<int> all;
            for (int v = 0; v < n; v++) all.push_back(v);
            return all;
        }
        vector<unordered_set<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].insert(e[1]);
            adj[e[1]].insert(e[0]);
        }
        vector<int> leaves;
        for (int v = 0; v < n; v++)
            if (adj[v].size() == 1) leaves.push_back(v);

        int remaining = n;
        // Each round removes every current leaf. Stop once one or two nodes are left: those are the centre.
        while (remaining > 2) {
            remaining -= leaves.size();
            vector<int> nextLeaves;
            for (int leaf : leaves) {
                for (int neighbour : adj[leaf]) {
                    adj[neighbour].erase(leaf);
                    if (adj[neighbour].size() == 1) nextLeaves.push_back(neighbour);
                }
            }
            leaves = nextLeaves;
        }
        return leaves;
    }
};
