class Solution {
public:
    vector<TreeNode*> delNodes(TreeNode* root, vector<int>& toDelete) {
        unordered_set<int> deleted(toDelete.begin(), toDelete.end());
        vector<TreeNode*> forest;
        TreeNode* top = cut(root, deleted, forest);
        if (top) forest.push_back(top);
        return forest;
    }

private:
    // Returns the node if it survives, otherwise null. Surviving children of a deleted node join the forest.
    TreeNode* cut(TreeNode* node, const unordered_set<int>& deleted, vector<TreeNode*>& forest) {
        if (!node) return nullptr;
        node->left = cut(node->left, deleted, forest);
        node->right = cut(node->right, deleted, forest);
        bool gone = deleted.count(node->val) > 0;
        if (gone) {
            if (node->left) forest.push_back(node->left);
            if (node->right) forest.push_back(node->right);
        }
        TreeNode* kept = gone ? nullptr : node;
        return kept;
    }
};
