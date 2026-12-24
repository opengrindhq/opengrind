using namespace std;

class Solution {
public:
    int longestConsecutive(TreeNode* root) {
        best = 0;
        if (root != nullptr) walk(root, 1);
        return best;
    }

private:
    int best = 0;

    // Walks down from node, where run is the length of the run ending at node.
    void walk(TreeNode* node, int run) {
        best = max(best, run);
        // The value a child must hold to continue the run.
        int nextValue = node->val + 1;
        for (TreeNode* child : {node->left, node->right}) {
            if (child != nullptr) walk(child, child->val == nextValue ? run + 1 : 1);
        }
    }
};
