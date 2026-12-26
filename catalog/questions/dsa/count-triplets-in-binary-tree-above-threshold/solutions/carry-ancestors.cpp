#include <vector>
using namespace std;

class Solution {
public:
    int countTriplets(TreeNode* root, int x) {
        if (root == nullptr) {
            return 0;
        }
        // Each entry holds a node, its depth, and the values of its grandparent and parent. A 0 stands for a missing one.
        struct Frame {
            TreeNode* node;
            int depth;
            int grand;
            int parent;
        };
        int count = 0;
        vector<Frame> stack;
        stack.push_back({root, 0, 0, 0});
        while (!stack.empty()) {
            Frame f = stack.back();
            stack.pop_back();
            int total = f.grand + f.parent + f.node->val;
            // A node at depth 0 or 1 has no grandparent, so no triplet ends there.
            if (f.depth >= 2 && total > x) {
                count++;
            }
            if (f.node->left != nullptr) {
                stack.push_back({f.node->left, f.depth + 1, f.parent, f.node->val});
            }
            if (f.node->right != nullptr) {
                stack.push_back({f.node->right, f.depth + 1, f.parent, f.node->val});
            }
        }
        return count;
    }
};
