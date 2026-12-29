#include <vector>
using namespace std;

class Solution {
public:
    int countGoodNodes(vector<vector<int>>& edges) {
        int n = (int)edges.size() + 1;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        // Walk down from the root, recording each node's parent.
        vector<int> parent(n, -1), todo = {0};
        while (!todo.empty()) {
            int cur = todo.back();
            todo.pop_back();
            for (int nxt : adj[cur]) {
                if (nxt != parent[cur]) {
                    parent[nxt] = cur;
                    todo.push_back(nxt);
                }
            }
        }

        int good = 0;
        for (int node = 0; node < n; node++) {
            // Walk down each child branch and count its nodes. `below` lists every node walked for this one.
            vector<int> below, sizes;
            for (int child : adj[node]) {
                if (child == parent[node]) continue;
                vector<int> branch = {child};
                for (size_t i = 0; i < branch.size(); i++) {
                    int cur = branch[i];
                    for (int nxt : adj[cur]) {
                        if (nxt != parent[cur]) branch.push_back(nxt);
                    }
                }
                below.insert(below.end(), branch.begin(), branch.end());
                sizes.push_back((int)branch.size());
            }
            bool same = true;
            for (int size : sizes) {
                if (size != sizes[0]) same = false;
            }
            if (same) good++;
        }
        return good;
    }
};
