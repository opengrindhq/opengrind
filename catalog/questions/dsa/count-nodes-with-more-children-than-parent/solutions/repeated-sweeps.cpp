#include <vector>
using namespace std;

class Solution {
public:
    int countNodes(int n, vector<vector<int>>& edges) {
        vector<int> parent(n, -1), found = {0};
        vector<bool> reached(n, false);
        reached[0] = true;
        while (!found.empty()) {
            // One sweep over all the pairs. Stop after a sweep that finds nothing new.
            found.clear();
            for (auto& e : edges) {
                int a = e[0], b = e[1];
                if (reached[a] == reached[b]) continue;
                int up = reached[a] ? a : b;
                int node = reached[a] ? b : a;
                parent[node] = up;
                reached[node] = true;
                found.push_back(node);
            }
        }
        vector<int> children(n, 0);
        for (int v = 1; v < n; v++) children[parent[v]]++;
        int count = 0;
        for (int v = 1; v < n; v++) {
            int mine = children[v];
            int above = children[parent[v]];
            if (mine > above) count++;
        }
        return count;
    }
};
