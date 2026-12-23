#include <vector>
using namespace std;

class Solution {
public:
    int rangeSumBST(TreeNode* root, int low, int high) {
        vector<int> values;
        vector<TreeNode*> stack;
        if (root) stack.push_back(root);
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            values.push_back(node->val);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        int total = 0;
        for (int v : values) {
            if (low <= v && v <= high) total += v;
        }
        return total;
    }
};
