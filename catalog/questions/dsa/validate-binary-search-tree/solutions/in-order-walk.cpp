#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    bool isValidBst(TreeNode* root) {
        vector<TreeNode*> stack;
        TreeNode* node = root;
        long long previous = LLONG_MIN;
        while (node != nullptr || !stack.empty()) {
            while (node != nullptr) {
                stack.push_back(node);
                node = node->left;
            }
            node = stack.back();
            stack.pop_back();
            // A valid tree gives strictly increasing values in this walk, so one previous value is enough.
            if (node->val <= previous) return false;
            previous = node->val;
            node = node->right;
        }
        return true;
    }
};
