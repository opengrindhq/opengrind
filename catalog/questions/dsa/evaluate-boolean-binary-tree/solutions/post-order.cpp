class Solution {
public:
    bool evaluateTree(TreeNode* root) {
        bool answer;
        if (root->left == nullptr) {
            // A leaf: its number is its answer.
            answer = root->val == 1;
        } else {
            bool left = evaluateTree(root->left);
            bool right = evaluateTree(root->right);
            if (root->val == 2) answer = left || right;
            else answer = left && right;
        }
        return answer;
    }
};
