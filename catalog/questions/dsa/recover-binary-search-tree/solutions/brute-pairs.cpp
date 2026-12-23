class Solution {
public:
    void recoverTree(TreeNode* root) {
        vector<TreeNode*> nodes;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node == nullptr) continue;
            nodes.push_back(node);
            stack.push_back(node->left);
            stack.push_back(node->right);
        }

        for (size_t i = 0; i < nodes.size(); i++) {
            for (size_t j = i + 1; j < nodes.size(); j++) {
                TreeNode* a = nodes[i];
                TreeNode* b = nodes[j];
                swap(a->val, b->val);
                vector<int> values = readInOrder(root);
                vector<int> falls;
                for (size_t k = 1; k < values.size(); k++) {
                    if (values[k - 1] >= values[k]) falls.push_back(k);
                }
                if (falls.empty()) return;
                swap(a->val, b->val);
            }
        }
    }

private:
    vector<int> readInOrder(TreeNode* top) {
        vector<int> read;
        vector<TreeNode*> pending;
        TreeNode* node = top;
        while (!pending.empty() || node != nullptr) {
            while (node != nullptr) {
                pending.push_back(node);
                node = node->left;
            }
            node = pending.back();
            pending.pop_back();
            read.push_back(node->val);
            node = node->right;
        }
        return read;
    }
};
