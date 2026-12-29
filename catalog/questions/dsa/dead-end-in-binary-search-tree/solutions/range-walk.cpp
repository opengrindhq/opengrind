#include <climits>
#include <vector>
using namespace std;

class Solution {
    // A node and the range of values that fit in its place: low to high, both included.
    struct Entry {
        TreeNode* node;
        int low;
        int high;
    };

public:
    bool isDeadEnd(TreeNode* root) {
        // Positive values start at 1. INT_MAX is far above every value, so it stands for no upper limit.
        vector<Entry> stack;
        if (root != nullptr) stack.push_back({root, 1, INT_MAX});
        while (!stack.empty()) {
            Entry entry = stack.back();
            stack.pop_back();
            TreeNode* node = entry.node;
            int low = entry.low;
            int high = entry.high;
            if (node->left == nullptr && node->right == nullptr) {
                // Only the leaf's own value fits here, so nothing is left for a child.
                if (low == high) return true;
            }
            // Going left ends the range just below this value; going right starts it just above.
            if (node->left != nullptr) stack.push_back({node->left, low, node->val - 1});
            if (node->right != nullptr) stack.push_back({node->right, node->val + 1, high});
        }
        return false;
    }
};
