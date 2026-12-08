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
        for (size_t k = 0; k < order.size(); k++)
            for (int c : children[order[k]]) order.push_back(c);
        vector<int> sub = value;
        for (int k = n - 1; k >= 0; k--) {
            int v = order[k];
            if (parent[v] != -1) sub[parent[v]] ^= sub[v];
        }
        long long total = 0;
        for (int x : sub) total += x;
        return (int)(total % 1000000007LL);
    }
};
