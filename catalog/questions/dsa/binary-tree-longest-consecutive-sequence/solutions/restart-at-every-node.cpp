using namespace std;

class Solution {
public:
    int longestConsecutive(TreeNode* root) {
        int best = 0;
        vector<TreeNode*> stack;
        if (root != nullptr) stack.push_back(root);
        while (!stack.empty()) {
            TreeNode* start = stack.back();
            stack.pop_back();
            int run = runFrom(start);
            best = max(best, run);
            for (TreeNode* child : {start->left, start->right}) {
                if (child != nullptr) stack.push_back(child);
            }
        }
        return best;
    }

private:
    // Length of the longest run that starts at node and goes down.
    int runFrom(TreeNode* node) {
        int longest = 1;
        int nextValue = node->val + 1;
        for (TreeNode* child : {node->left, node->right}) {
            if (child != nullptr && child->val == nextValue) {
                longest = max(longest, 1 + runFrom(child));
            }
        }
        return longest;
    }
};
