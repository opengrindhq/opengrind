using namespace std;

class Solution {
public:
    int longestConsecutive(TreeNode* root) {
        if (root == nullptr) return 0;
        int best = 0;
        walk(root, 1, best);
        return best;
    }

private:
    // Walks down from node, where run is the length of the run ending at node.
    void walk(TreeNode* node, int run, int& best) {
        if (run > best) best = run;
        if (node->left) walk(node->left, node->left->val == node->val + 1 ? run + 1 : 1, best);
        if (node->right) walk(node->right, node->right->val == node->val + 1 ? run + 1 : 1, best);
    }
};
