#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* pruneTree(TreeNode* root) {
        return prune(root);
    }

private:
    // The nodes the latest search looked at.
    vector<TreeNode*> seen;

    // Is there a 1 in this subtree? The search stops at the first one it meets.
    bool hasOne(TreeNode* node) {
        if (node == nullptr) return false;
        seen.push_back(node);
        return node->val == 1 || hasOne(node->left) || hasOne(node->right);
    }

    // Returns the node if its subtree holds a 1, otherwise nullptr.
    TreeNode* prune(TreeNode* node) {
        if (node == nullptr) return nullptr;
        seen.clear();
        bool found = hasOne(node);
        if (!found) return nullptr;
        node->left = prune(node->left);
        node->right = prune(node->right);
        return node;
    }
};
