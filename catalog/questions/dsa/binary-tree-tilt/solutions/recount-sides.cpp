#include <cstdlib>
using namespace std;

class Solution {
public:
    long long findTilt(TreeNode* root) {
        long long total = 0;
        visit(root, total);
        return total;
    }

private:
    // Adds up every value in the subtree, from nothing.
    long long subtreeSum(TreeNode* node) {
        if (node == nullptr) return 0;
        return node->val + subtreeSum(node->left) + subtreeSum(node->right);
    }

    void visit(TreeNode* node, long long& total) {
        if (node == nullptr) return;
        long long left = subtreeSum(node->left);
        long long right = subtreeSum(node->right);
        long long tilt = llabs(left - right);
        total += tilt;
        visit(node->left, total);
        visit(node->right, total);
    }
};
