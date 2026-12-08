#include <vector>
#include <queue>
using namespace std;

class Solution {
public:
    vector<int> bstToMinHeap(TreeNode* root) {
        vector<TreeNode*> nodes;
        collect(root, nodes);
        vector<int> vals;
        for (TreeNode* node : nodes) {
            vals.push_back(node->val);
        }
        queue<TreeNode*> q;
        q.push(root);
        int i = 0;
        while (!q.empty()) {
            TreeNode* node = q.front();
            q.pop();
            node->val = vals[i++];
            if (node->left) q.push(node->left);
            if (node->right) q.push(node->right);
        }
        vector<int> out;
        preorder(root, out);
        return out;
    }

    void collect(TreeNode* node, vector<TreeNode*>& nodes) {
        if (!node) return;
        collect(node->left, nodes);
        nodes.push_back(node);
        collect(node->right, nodes);
    }

    void preorder(TreeNode* node, vector<int>& out) {
        if (!node) return;
        out.push_back(node->val);
        preorder(node->left, out);
        preorder(node->right, out);
    }
};
