class Solution {
public:
    bool isSameTree(TreeNode* p, TreeNode* q) {
        // p and q are the nodes in one place of the two trees; nullptr is an empty place.
        if (p == nullptr || q == nullptr) {
            // Two empty places agree; a node against an empty place does not.
            return p == q;
        }
        return p->val == q->val && isSameTree(p->left, q->left) && isSameTree(p->right, q->right);
    }
};
