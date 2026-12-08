#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* buildTree(vector<int>& parent) {
        int n = parent.size();
        vector<TreeNode*> nodes(n);
        vector<vector<int>> kids(n);
        for (int i = 0; i < n; i++) nodes[i] = new TreeNode(i);
        int root = 0;
        for (int i = 0; i < n; i++) {
            if (parent[i] == -1) root = i;
            else kids[parent[i]].push_back(i);
        }
        for (int p = 0; p < n; p++) {
            if (kids[p].size() > 0) nodes[p]->left = nodes[kids[p][0]];
            if (kids[p].size() > 1) nodes[p]->right = nodes[kids[p][1]];
        }
        return nodes[root];
    }
};
