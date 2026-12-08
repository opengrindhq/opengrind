#include <vector>
using namespace std;

class Solution {
public:
    bool isSubPath(ListNode* head, TreeNode* root) {
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node == nullptr) continue;
            if (matches(head, node)) return true;
            stack.push_back(node->left);
            stack.push_back(node->right);
        }
        return false;
    }

private:
    bool matches(ListNode* cur, TreeNode* node) {
        if (cur == nullptr) return true;
        if (node == nullptr || node->val != cur->val) return false;
        return matches(cur->next, node->left) || matches(cur->next, node->right);
    }
};
