class Solution {
public:
    void recoverTree(TreeNode* root) {
        vector<TreeNode*> nodes;
        vector<int> values;
        vector<TreeNode*> pending;
        TreeNode* node = root;
        while (!pending.empty() || node != nullptr) {
            while (node != nullptr) {
                pending.push_back(node);
                node = node->left;
            }
            node = pending.back();
            pending.pop_back();
            nodes.push_back(node);
            values.push_back(node->val);
            node = node->right;
        }

        TreeNode* first = nullptr;
        TreeNode* second = nullptr;
        for (size_t k = 0; k + 1 < nodes.size(); k++) {
            int earlier = values[k];
            int later = values[k + 1];
            if (earlier > later) {
                if (first == nullptr) first = nodes[k];
                second = nodes[k + 1];
            }
        }
        swap(first->val, second->val);
    }
};
