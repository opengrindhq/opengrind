#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findSubtreeSizes(vector<int>& parent, string s) {
        int n = parent.size();
        // Find each node's new parent by climbing its original ancestors.
        vector<int> newParent(n, -1);
        for (int x = 1; x < n; x++) {
            int y = parent[x];
            while (y != -1 && s[y] != s[x]) y = parent[y];
            newParent[x] = y != -1 ? y : parent[x];
        }

        // Every node adds one to itself and to each of its final ancestors.
        vector<int> size(n, 0);
        for (int v = 0; v < n; v++) {
            int u = v;
            while (u != -1) {
                size[u]++;
                u = newParent[u];
            }
        }
        return size;
    }
};
