#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool twoSumBsts(TreeNode* root1, TreeNode* root2, int target) {
        // Remember every value of the first tree, then look up each partner from the second tree.
        unordered_set<int> first;
        vector<TreeNode*> pending{root1};
        while (!pending.empty()) {
            TreeNode* node = pending.back();
            pending.pop_back();
            first.insert(node->val);
            if (node->left) pending.push_back(node->left);
            if (node->right) pending.push_back(node->right);
        }
        pending.assign(1, root2);
        while (!pending.empty()) {
            TreeNode* node = pending.back();
            pending.pop_back();
            int need = target - node->val;
            if (first.count(need)) return true;
            if (node->left) pending.push_back(node->left);
            if (node->right) pending.push_back(node->right);
        }
        return false;
    }
};
