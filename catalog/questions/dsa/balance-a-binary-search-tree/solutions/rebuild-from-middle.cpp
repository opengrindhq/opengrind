#include <stack>
#include <vector>
using namespace std;

static TreeNode* buildRange(const vector<int>& values, size_t lo, size_t hi) {
    if (lo >= hi) return nullptr;
    size_t mid = (lo + hi) / 2;
    return new TreeNode(values[mid], buildRange(values, lo, mid), buildRange(values, mid + 1, hi));
}

class Solution {
public:
    TreeNode* balanceBst(TreeNode* root) {
        vector<int> values;
        stack<TreeNode*> pending;
        TreeNode* node = root;
        while (!pending.empty() || node != nullptr) {
            while (node != nullptr) {
                pending.push(node);
                node = node->left;
            }
            node = pending.top();
            pending.pop();
            values.push_back(node->val);
            node = node->right;
        }
        return buildRange(values, 0, values.size());
    }
};
