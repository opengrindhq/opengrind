#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int sumEvenGrandparent(TreeNode* root) {
        int total = 0;
        // Each entry: a node, its parent's value and its grandparent's value.
        // Nothing is above the root, so both start at 1: odd, so it never counts.
        vector<tuple<TreeNode*, int, int>> stack;
        stack.push_back(make_tuple(root, 1, 1));
        while (!stack.empty()) {
            tuple<TreeNode*, int, int> top = stack.back();
            stack.pop_back();
            TreeNode* node = get<0>(top);
            int parent = get<1>(top);
            int grand = get<2>(top);
            if (grand % 2 == 0) total += node->val;
            for (TreeNode* child : {node->left, node->right}) {
                // One level down, this node is the parent and its parent is the grandparent.
                if (child != nullptr) stack.push_back(make_tuple(child, node->val, parent));
            }
        }
        return total;
    }
};
