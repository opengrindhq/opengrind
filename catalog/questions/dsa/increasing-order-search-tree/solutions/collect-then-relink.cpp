#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* increasingBST(TreeNode* root) {
        vector<TreeNode*> order;
        vector<TreeNode*> stack;
        TreeNode* node = root;
        while (!stack.empty() || node) {
            while (node) {
                stack.push_back(node);
                node = node->left;
            }
            node = stack.back();
            stack.pop_back();
            order.push_back(node);
            node = node->right;
        }
        TreeNode* dummy = new TreeNode(0, nullptr, nullptr);
        TreeNode* tail = dummy;
        for (TreeNode* item : order) {
            item->left = nullptr;
            tail->right = item;
            tail = item;
        }
        tail->right = nullptr;
        return dummy->right;
    }
};
