#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int pseudoPalindromicPaths(TreeNode* root) {
        int count = 0;
        // Each entry is a node and the mask handed down to it: bit d is 1 when digit d has an odd count above the node.
        vector<pair<TreeNode*, int>> stack;
        stack.push_back(make_pair(root, 0));
        while (!stack.empty()) {
            TreeNode* node = stack.back().first;
            int above = stack.back().second;
            stack.pop_back();
            int digit = node->val;
            int odd = above ^ (1 << digit);  // flip this digit's bit
            if (node->left == nullptr && node->right == nullptr) {
                int lower = odd - 1;
                int rest = odd & lower;  // the lowest 1 is gone, so nothing is left if it was the only one
                if (rest == 0) count++;
            } else {
                if (node->left != nullptr) stack.push_back(make_pair(node->left, odd));
                if (node->right != nullptr) stack.push_back(make_pair(node->right, odd));
            }
        }
        return count;
    }
};
