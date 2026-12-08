#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int pseudoPalindromicPaths(TreeNode* root) {
        int count = 0;
        // Each entry is a node and the odd-count digits above it, one bit per digit.
        vector<pair<TreeNode*, int>> stack;
        stack.push_back(make_pair(root, 0));
        while (!stack.empty()) {
            pair<TreeNode*, int> top = stack.back();
            stack.pop_back();
            TreeNode* node = top.first;
            int odd = top.second ^ (1 << node->val);
            if (node->left == nullptr && node->right == nullptr) {
                if ((odd & (odd - 1)) == 0) count++;  // zero bits or one bit set
            } else {
                if (node->left != nullptr) stack.push_back(make_pair(node->left, odd));
                if (node->right != nullptr) stack.push_back(make_pair(node->right, odd));
            }
        }
        return count;
    }
};
