#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    bool isValidBst(TreeNode* root) {
        vector<TreeNode*> stack;
        TreeNode* node = root;
        // Below every 32-bit value, so the first value visited always passes.
        long long previous = LLONG_MIN;
        while (node != nullptr || !stack.empty()) {
            // Go down the left side, keeping each node on the stack to come back to.
            while (node != nullptr) {
                stack.push_back(node);
                node = node->left;
            }
            TreeNode* current = stack.back();
            stack.pop_back();
            // A valid tree gives strictly increasing values in this walk, so one previous value is enough.
            if (current->val <= previous) return false;
            previous = current->val;
            node = current->right;
        }
        return true;
    }
};
