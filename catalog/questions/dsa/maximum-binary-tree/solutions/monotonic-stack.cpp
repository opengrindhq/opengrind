#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* constructMaximumBinaryTree(vector<int>& nums) {
        vector<TreeNode*> stack;
        for (int v : nums) {
            TreeNode* node = new TreeNode(v, nullptr, nullptr);
            TreeNode* last = nullptr;
            while (!stack.empty() && stack.back()->val < v) {
                last = stack.back();
                stack.pop_back();
            }
            node->left = last;
            if (!stack.empty()) stack.back()->right = node;
            stack.push_back(node);
        }
        return stack.front();
    }
};
