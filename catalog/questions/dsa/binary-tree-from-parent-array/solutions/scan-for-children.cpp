#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* buildTree(vector<int>& parent) {
        int n = parent.size();
        vector<TreeNode*> nodes(n);
        for (int i = 0; i < n; i++) nodes[i] = new TreeNode(i);
        int root = 0;
        for (int p = 0; p < n; p++) {
            if (parent[p] == -1) root = p;
            vector<int> kids;
            for (int i = 0; i < n; i++) {  // read the whole list to find who names p
                if (parent[i] == p) kids.push_back(i);
            }
            if (kids.size() > 0) nodes[p]->left = nodes[kids[0]];
            if (kids.size() > 1) nodes[p]->right = nodes[kids[1]];
        }
        return nodes[root];
    }
};
