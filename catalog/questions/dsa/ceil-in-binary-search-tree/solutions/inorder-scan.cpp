class Solution {
public:
    int ceilInBst(TreeNode* root, int key) {
        vector<int> values;
        vector<TreeNode*> stack;
        TreeNode* node = root;
        while (!stack.empty() || node) {
            while (node) {
                stack.push_back(node);
                node = node->left;
            }
            node = stack.back();
            stack.pop_back();
            values.push_back(node->val);
            node = node->right;
        }
        int best = -1;
        for (int v : values) {
            if (v >= key && (best == -1 || v < best)) {
                best = v;
            }
        }
        return best;
    }
};
