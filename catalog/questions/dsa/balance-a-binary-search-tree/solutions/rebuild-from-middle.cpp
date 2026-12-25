#include <stack>
#include <vector>
using namespace std;

static TreeNode* buildRange(const vector<int>& values, int lo, int hi) {
    // Builds the tree for the positions from lo up to, but not including, hi.
    if (lo >= hi) return nullptr;
    int mid = (lo + hi) / 2;
    TreeNode* made = new TreeNode(values[mid]);
    made->left = buildRange(values, lo, mid);
    made->right = buildRange(values, mid + 1, hi);
    return made;
}

class Solution {
public:
    TreeNode* balanceBst(TreeNode* root) {
        // Read the values in order with an explicit stack, so a 10,000-node chain never overflows the call stack.
        vector<int> values;
        stack<TreeNode*> pending;
        TreeNode* node = root;
        while (!pending.empty() || node != nullptr) {
            while (node != nullptr) {
                pending.push(node);
                node = node->left;
            }
            TreeNode* top = pending.top();
            pending.pop();
            values.push_back(top->val);
            node = top->right;
        }
        return buildRange(values, 0, (int)values.size());
    }
};
