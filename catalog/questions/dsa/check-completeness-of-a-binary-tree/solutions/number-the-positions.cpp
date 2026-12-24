class Solution {
public:
    // Number the nodes as a heap would: the root is 1, and a node's children are 2p and 2p + 1.
    bool isCompleteTree(TreeNode* root) {
        int total = count(root);
        return fits(root, 1, total);
    }

private:
    int count(TreeNode* node) {
        return node == nullptr ? 0 : 1 + count(node->left) + count(node->right);
    }

    // A tree is complete exactly when every node's number is at most the total.
    bool fits(TreeNode* node, int number, int total) {
        if (node == nullptr) return true;
        if (number > total) return false;
        return fits(node->left, 2 * number, total) && fits(node->right, 2 * number + 1, total);
    }
};
