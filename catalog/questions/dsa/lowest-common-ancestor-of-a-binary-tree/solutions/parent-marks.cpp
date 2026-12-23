#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* lowestCommonAncestor(TreeNode* root, TreeNode* p, TreeNode* q) {
        unordered_map<TreeNode*, TreeNode*> parent;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node->left != nullptr) {
                parent[node->left] = node;
                stack.push_back(node->left);
            }
            if (node->right != nullptr) {
                parent[node->right] = node;
                stack.push_back(node->right);
            }
        }
        unordered_set<TreeNode*> marked;
        TreeNode* ancestor = p;
        while (ancestor != nullptr) {
            marked.insert(ancestor);
            ancestor = parent.count(ancestor) ? parent[ancestor] : nullptr;
        }
        TreeNode* candidate = q;
        while (marked.count(candidate) == 0) {
            candidate = parent[candidate];
        }
        return candidate;
    }
};
