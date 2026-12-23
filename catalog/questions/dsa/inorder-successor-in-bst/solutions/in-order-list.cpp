#include <vector>
using namespace std;

class Solution {
    void walk(TreeNode* node, vector<TreeNode*>& order) {
        if (node == nullptr) return;
        walk(node->left, order);
        order.push_back(node);
        walk(node->right, order);
    }

public:
    TreeNode* inorderSuccessor(TreeNode* root, TreeNode* p) {
        vector<TreeNode*> nodes;
        walk(root, nodes);
        int n = nodes.size();
        for (int i = 0; i < n; i++) {
            if (nodes[i]->val == p->val) {
                return i + 1 < n ? nodes[i + 1] : nullptr;
            }
        }
        return nullptr;
    }
};
