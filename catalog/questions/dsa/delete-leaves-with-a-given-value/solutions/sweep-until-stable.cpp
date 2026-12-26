#include <vector>
using namespace std;

class Solution {
    // A node still to look at, with the parent it hangs from and the side it hangs on.
    struct Item {
        TreeNode* parent;
        char side;
        TreeNode* node;
    };

public:
    TreeNode* removeLeafNodes(TreeNode* root, int target) {
        // Sweep the whole tree, cutting every target leaf, and repeat until a sweep cuts nothing.
        while (true) {
            vector<TreeNode*> cut;  // the nodes this sweep cuts
            int looked = 0;         // how many nodes this sweep looks at
            vector<Item> stack{{nullptr, ' ', root}};
            while (!stack.empty()) {
                auto [parent, side, node] = stack.back();
                stack.pop_back();
                if (!node) continue;
                looked++;
                if (!node->left && !node->right && node->val == target) {
                    cut.push_back(node);
                    if (!parent) return nullptr;
                    if (side == 'l') parent->left = nullptr;
                    else parent->right = nullptr;
                    continue;
                }
                stack.push_back({node, 'l', node->left});
                stack.push_back({node, 'r', node->right});
            }
            if (cut.empty()) return root;
        }
    }
};
