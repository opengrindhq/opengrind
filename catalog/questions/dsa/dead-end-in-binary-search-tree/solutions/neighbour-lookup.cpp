#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool isDeadEnd(TreeNode* root) {
        unordered_set<int> values;
        vector<int> leaves;
        vector<TreeNode*> stack;
        if (root != nullptr) stack.push_back(root);
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            values.insert(node->val);
            if (node->left == nullptr && node->right == nullptr) leaves.push_back(node->val);
            if (node->left != nullptr) stack.push_back(node->left);
            if (node->right != nullptr) stack.push_back(node->right);
        }
        for (int v : leaves) {
            int below = v - 1;
            int above = v + 1;
            // A leaf of 1 has nothing on its left, since 0 is not a valid value.
            bool leftFull = v == 1 || values.count(below) > 0;
            if (leftFull && values.count(above) > 0) return true;
        }
        return false;
    }
};
