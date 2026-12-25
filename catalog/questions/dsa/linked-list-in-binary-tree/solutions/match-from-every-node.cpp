#include <vector>
using namespace std;

class Solution {
public:
    bool isSubPath(ListNode* head, TreeNode* root) {
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* start = stack.back();
            stack.pop_back();
            if (start == nullptr) continue;
            if (matches(head, start)) return true;
            stack.push_back(start->left);
            stack.push_back(start->right);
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
