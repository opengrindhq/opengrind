#include <algorithm>
#include <climits>

using namespace std;

class Solution {
    // What each subtree reports to its parent.
    struct SubtreeInfo {
        bool isBST;
        int sum;
        int minVal;
        int maxVal;
    };

    // The empty tree is a search tree with sum 0.
    int maxSum = 0;

    SubtreeInfo dfs(TreeNode* node) {
        if (!node) {
            // An empty side never blocks its parent: its smallest is above everything, its largest below.
            return {true, 0, INT_MAX, INT_MIN};
        }

        SubtreeInfo left = dfs(node->left);
        SubtreeInfo right = dfs(node->right);

        bool isBST = left.isBST && right.isBST && left.maxVal < node->val && node->val < right.minVal;
        int currSum = 0, minVal = 0, maxVal = 0;
        if (isBST) {
            currSum = node->val + left.sum + right.sum;
            minVal = min(node->val, left.minVal);
            maxVal = max(node->val, right.maxVal);
            maxSum = max(maxSum, currSum);
        }

        SubtreeInfo report = {isBST, currSum, minVal, maxVal};
        return report;
    }

public:
    int maxSumBST(TreeNode* root) {
        maxSum = 0;
        dfs(root);
        return maxSum;
    }
};
