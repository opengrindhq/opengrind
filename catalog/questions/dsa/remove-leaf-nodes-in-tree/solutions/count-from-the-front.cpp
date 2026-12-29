#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> removeLeaves(vector<int>& tree) {
        // Nodes are numbered in the order the list names them. Node u's entry is its child count and its children's values.
        vector<int> value{tree[0]};
        vector<int> depth{0};
        vector<vector<int>> levels;
        for (int u = 0; u < (int)value.size(); u++) {
            int node = value[u];
            // Entries have different lengths, so step over the u entries before this one.
            int pos = 1;
            for (int k = 0; k < u; k++) pos += 1 + tree[pos];
            int count = tree[pos];
            for (int j = 0; j < count; j++) {
                value.push_back(tree[pos + 1 + j]);
                depth.push_back(depth[u] + 1);
            }
            // A count of 0 is a leaf, so it is left out.
            if (count > 0) {
                if (depth[u] == (int)levels.size()) levels.push_back({});
                levels[depth[u]].push_back(node);
            }
        }
        return levels;
    }
};
