class Solution {
public:
    vector<TreeNode*> delNodes(TreeNode* root, vector<int>& toDelete) {
        unordered_set<int> deleted(toDelete.begin(), toDelete.end());
        // Record each node's parent first, without changing the tree.
        unordered_map<TreeNode*, TreeNode*> parent;
        vector<TreeNode*> nodes;
        vector<pair<TreeNode*, TreeNode*>> stack;
        if (root) stack.push_back({root, nullptr});
        while (!stack.empty()) {
            auto [node, above] = stack.back();
            stack.pop_back();
            nodes.push_back(node);
            parent[node] = above;
            for (TreeNode* child : {node->left, node->right}) {
                if (child) stack.push_back({child, node});
            }
        }
        vector<TreeNode*> forest;
        for (TreeNode* node : nodes) {
            bool gone = deleted.count(node->val) > 0;
            TreeNode* above = parent[node];
            // A survivor with no surviving parent is the top of a tree of its own.
            bool top = !gone && (!above || deleted.count(above->val) > 0);
            if (top) forest.push_back(copy(node, deleted));
        }
        return forest;
    }

private:
    // A fresh copy of the surviving part under node; a deleted node ends the copy.
    TreeNode* copy(TreeNode* node, const unordered_set<int>& deleted) {
        if (!node || deleted.count(node->val)) return nullptr;
        TreeNode* fresh = new TreeNode(node->val);
        fresh->left = copy(node->left, deleted);
        fresh->right = copy(node->right, deleted);
        return fresh;
    }
};
