class Solution {
public:
    int countNodes(TreeNode* root) {
        if (!root) return 0;
        int leftCount = countNodes(root->left);
        int rightCount = countNodes(root->right);
        int total = 1 + leftCount + rightCount;
        return total;
    }
};
