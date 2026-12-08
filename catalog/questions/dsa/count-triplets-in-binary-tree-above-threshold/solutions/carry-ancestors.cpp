#include <vector>
using namespace std;

class Solution {
public:
    int countTriplets(TreeNode* root, int x) {
        if (root == nullptr) {
            return 0;
        }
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
            if (f.depth >= 2 && f.grand + f.parent + f.node->val > x) {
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
