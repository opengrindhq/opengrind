class Solution {
public:
    int sumRootToLeaf(TreeNode* root) {
        return walk(root, 0);
    }

private:
    int walk(TreeNode* node, int soFar) {
        if (node == nullptr) return 0;
        soFar = soFar * 2 + node->val;
        if (node->left == nullptr && node->right == nullptr) return soFar;
        return walk(node->left, soFar) + walk(node->right, soFar);
    }
};
