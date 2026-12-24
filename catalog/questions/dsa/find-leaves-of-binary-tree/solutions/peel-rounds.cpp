#include <vector>
using namespace std;

class Solution {
    // Returns what is left of the tree under node: nothing, when node is a leaf.
    TreeNode* cut(TreeNode* node, vector<int>& leaves) {
        if (node == nullptr) return nullptr;
        if (node->left == nullptr && node->right == nullptr) {
            leaves.push_back(node->val);
            return nullptr;
        }
        node->left = cut(node->left, leaves);
        node->right = cut(node->right, leaves);
        return node;
    }

public:
    vector<vector<int>> findLeaves(TreeNode* root) {
        vector<vector<int>> groups;
        while (root != nullptr) {
            vector<int> leaves;
            root = cut(root, leaves);
            groups.push_back(leaves);
        }
        return groups;
    }
};
