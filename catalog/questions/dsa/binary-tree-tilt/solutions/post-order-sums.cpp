#include <cstdlib>
using namespace std;

class Solution {
public:
    long long findTilt(TreeNode* root) {
        long long total = 0;
        subtreeSum(root, total);
        return total;
    }

private:
    long long subtreeSum(TreeNode* node, long long& total) {
        if (node == nullptr) return 0;
        long long left = subtreeSum(node->left, total);
        long long right = subtreeSum(node->right, total);
        long long tilt = llabs(left - right);
        total += tilt;
        long long subtree = left + right + node->val;
        return subtree;
    }
};
