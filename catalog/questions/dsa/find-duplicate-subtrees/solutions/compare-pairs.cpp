class Solution {
public:
    vector<TreeNode*> findDuplicateSubtrees(TreeNode* root) {
        // Every node, level by level: the list grows while it is walked.
        vector<TreeNode*> nodes = {root};
        for (int k = 0; k < (int)nodes.size(); k++) {
            TreeNode* each = nodes[k];
            if (each->left) nodes.push_back(each->left);
            if (each->right) nodes.push_back(each->right);
        }
        vector<TreeNode*> answer;
        for (int i = 0; i < (int)nodes.size(); i++) {
            TreeNode* node = nodes[i];
            // The first earlier node with the same subtree, or -1.
            int match = -1;
            for (int j = 0; j < i && match < 0; j++) {
                if (same(node, nodes[j])) match = j;
            }
            bool reported = false;
            if (match >= 0) {
                for (TreeNode* kept : answer) {
                    if (same(node, kept)) {
                        reported = true;
                        break;
                    }
                }
            }
            if (match >= 0 && !reported) answer.push_back(node);
        }
        return answer;
    }

private:
    // Two missing children match; a node never matches a missing child.
    bool same(TreeNode* a, TreeNode* b) {
        if (!a || !b) return a == b;
        return a->val == b->val && same(a->left, b->left) && same(a->right, b->right);
    }
};
