using namespace std;

class Solution {
public:
    int countUnivalueSubtrees(TreeNode* root) {
        return count(root);
    }

private:
    // True when every node from here down holds this value. Stops at the first that doesn't.
    bool sameAs(TreeNode* node, int value) {
        if (node == nullptr) return true;
        return node->val == value && sameAs(node->left, value) && sameAs(node->right, value);
    }

    int count(TreeNode* node) {
        if (node == nullptr) return 0;
        bool univalue = sameAs(node, node->val);
        return (univalue ? 1 : 0) + count(node->left) + count(node->right);
    }
};
