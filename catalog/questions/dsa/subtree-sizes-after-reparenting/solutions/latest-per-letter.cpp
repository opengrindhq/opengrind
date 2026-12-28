#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findSubtreeSizes(vector<int>& parent, string s) {
        int n = parent.size();
        vector<vector<int>> children(n);
        for (int i = 1; i < n; i++) children[parent[i]].push_back(i);

        // latest[c] is the deepest node on the current path whose letter is c, or -1.
        vector<int> latest(26, -1), saved(n, -1), newParent(n, -1), order;
        vector<int> stack = {0};
        while (!stack.empty()) {
            int v = stack.back();
            stack.pop_back();
            if (v < 0) {
                int node = ~v;
                int c = s[node] - 'a';
                int nearest = saved[node];
                latest[c] = nearest;  // put back what this node replaced
                continue;
            }
            int c = s[v] - 'a';
            int nearest = latest[c];
            newParent[v] = nearest != -1 ? nearest : parent[v];
            order.push_back(v);
            saved[v] = nearest;
            latest[c] = v;
            stack.push_back(~v);
            for (int w : children[v]) stack.push_back(w);
        }

        vector<int> size(n, 1);
        for (int k = n - 1; k >= 0; k--) {
            int u = order[k];
            int above = newParent[u];
            if (above != -1) size[above] += size[u];
        }
        return size;
    }
};
