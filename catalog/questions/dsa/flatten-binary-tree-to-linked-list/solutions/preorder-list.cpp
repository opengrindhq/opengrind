class Solution {
public:
    void flatten(TreeNode* root) {
        vector<TreeNode*> nodes;
        vector<TreeNode*> stack;
        if (root != nullptr) stack.push_back(root);
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            nodes.push_back(node);
            if (node->right != nullptr) stack.push_back(node->right);
            if (node->left != nullptr) stack.push_back(node->left);
        }
        for (size_t i = 0; i + 1 < nodes.size(); i++) {
            TreeNode* current = nodes[i];
            TreeNode* following = nodes[i + 1];
            current->left = nullptr;
            current->right = following;
        }
        if (!nodes.empty()) {
            nodes.back()->left = nullptr;
            nodes.back()->right = nullptr;
        }
    }
};
