#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool twoSumBsts(TreeNode* root1, TreeNode* root2, int target) {
        // Remember every value of the first tree, then look up each partner from the second tree.
        unordered_set<int> first;
        vector<TreeNode*> stack{root1};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            first.insert(node->val);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        stack.assign(1, root2);
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (first.count(target - node->val)) return true;
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        return false;
    }
};
