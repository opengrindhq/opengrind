#include <vector>
using namespace std;

class Solution {
public:
    int sumSubtreeXor(vector<int>& parent, vector<int>& value) {
        int n = parent.size();
        vector<vector<int>> children(n);
        int root = 0;
        for (int i = 0; i < n; i++) {
            if (parent[i] == -1) root = i;
            else children[parent[i]].push_back(i);
        }
        vector<int> order = {root};
        for (size_t k = 0; k < order.size(); k++) {
            int u = order[k];
            for (int c : children[u]) order.push_back(c);
        }
        vector<int> sub = value;
        for (int k = n - 1; k >= 0; k--) {
            int v = order[k];
            if (v != root) {
                int up = parent[v];
                sub[up] ^= sub[v];
            }
        }
        long long total = 0;
        for (int x : sub) total += x;
        return (int)(total % 1000000007LL);
    }
};
