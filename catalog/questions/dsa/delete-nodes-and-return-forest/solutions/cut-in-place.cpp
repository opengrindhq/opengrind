class Solution {
public:
    vector<TreeNode*> delNodes(TreeNode* root, vector<int>& toDelete) {
        unordered_set<int> del(toDelete.begin(), toDelete.end());
        vector<TreeNode*> forest;
        TreeNode* top = cut(root, del, forest);
        if (top) forest.push_back(top);
        return forest;
    }

private:
    TreeNode* cut(TreeNode* node, const unordered_set<int>& del, vector<TreeNode*>& forest) {
        if (!node) return nullptr;
        node->left = cut(node->left, del, forest);
        node->right = cut(node->right, del, forest);
        if (!del.count(node->val)) return node;
        if (node->left) forest.push_back(node->left);
        if (node->right) forest.push_back(node->right);
        return nullptr;
    }
};
