#include <vector>
using namespace std;

class Solution {
public:
    bool twoSumBsts(TreeNode* root1, TreeNode* root2, int target) {
        // For each value of the first tree, search the second tree for its partner.
        vector<TreeNode*> pending{root1};
        while (!pending.empty()) {
            TreeNode* node = pending.back();
            pending.pop_back();
            int need = target - node->val;
            TreeNode* cur = root2;
            while (cur && cur->val != need) cur = need < cur->val ? cur->left : cur->right;
            if (cur) return true;
            if (node->left) pending.push_back(node->left);
            if (node->right) pending.push_back(node->right);
        }
        return false;
    }
};
