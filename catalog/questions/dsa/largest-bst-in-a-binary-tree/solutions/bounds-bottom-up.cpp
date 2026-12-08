#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int largestBstSize(TreeNode* root) {
        const int INF = 1000000000;
        // Preorder list: a parent always comes before its children.
        vector<TreeNode*> order;
        vector<TreeNode*> stack;
        stack.push_back(root);
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            order.push_back(node);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        // Info per node: is a search tree, size, smallest value, largest value.
        struct Info { bool ok; int size; int lo; int hi; };
        Info empty = {true, 0, INF, -INF};
        unordered_map<TreeNode*, Info> info;
        int best = 0;
        for (int k = (int)order.size() - 1; k >= 0; k--) {
            TreeNode* node = order[k];
            Info left = node->left ? info[node->left] : empty;
            Info right = node->right ? info[node->right] : empty;
            if (left.ok && right.ok && left.hi < node->val && node->val < right.lo) {
                int size = left.size + right.size + 1;
                best = max(best, size);
                Info mine = {true, size, min(left.lo, node->val), max(right.hi, node->val)};
                info[node] = mine;
            } else {
                Info mine = {false, 0, 0, 0};
                info[node] = mine;
            }
        }
        return best;
    }
};
