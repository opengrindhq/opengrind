#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool isSubtree(TreeNode* root, TreeNode* subRoot) {
        vector<TreeNode*> nodes;
        if (root != nullptr) {
            nodes.push_back(root);
        }
        while (!nodes.empty()) {
            TreeNode* node = nodes.back();
            nodes.pop_back();
            if (sameTree(node, subRoot)) {
                return true;
            }
            if (node->left != nullptr) {
                nodes.push_back(node->left);
            }
            if (node->right != nullptr) {
                nodes.push_back(node->right);
            }
        }
        return false;
    }

private:
    bool sameTree(TreeNode* a, TreeNode* b) {
        vector<pair<TreeNode*, TreeNode*>> pending;
        pending.push_back(make_pair(a, b));
        while (!pending.empty()) {
            pair<TreeNode*, TreeNode*> cur = pending.back();
            pending.pop_back();
            TreeNode* x = cur.first;
            TreeNode* y = cur.second;
            if (x == nullptr || y == nullptr) {
                if (x != y) {
                    return false;
                }
                continue;
            }
            if (x->val != y->val) {
                return false;
            }
            pending.push_back(make_pair(x->left, y->left));
            pending.push_back(make_pair(x->right, y->right));
        }
        return true;
    }
};
