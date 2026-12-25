class Solution {
public:
    TreeNode* bstToGst(TreeNode* root) {
        vector<int> values;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            values.push_back(node->val);
            if (node->left != nullptr) stack.push_back(node->left);
            if (node->right != nullptr) stack.push_back(node->right);
        }
        stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            int original = node->val;
            vector<int> larger;
            for (int v : values) {
                if (v > original) larger.push_back(v);
            }
            int added = 0;
            for (int v : larger) added += v;
            node->val = original + added;
            if (node->left != nullptr) stack.push_back(node->left);
            if (node->right != nullptr) stack.push_back(node->right);
        }
        return root;
    }
};
