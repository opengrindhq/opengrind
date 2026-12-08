#include <algorithm>
#include <climits>

using namespace std;

class Solution {
    struct SubtreeInfo {
        bool isBST;
        int sum;
        int minVal;
        int maxVal;
    };

    int maxSum = 0;

    SubtreeInfo dfs(TreeNode* node) {
        if (!node) {
            return {true, 0, INT_MAX, INT_MIN};
        }

        SubtreeInfo left = dfs(node->left);
        SubtreeInfo right = dfs(node->right);

        if (left.isBST && right.isBST && left.maxVal < node->val && node->val < right.minVal) {
            int currSum = node->val + left.sum + right.sum;
            maxSum = max(maxSum, currSum);
            return {
                true,
                currSum,
                min(node->val, left.minVal),
                max(node->val, right.maxVal)
            };
        }

        return {false, 0, 0, 0};
    }

public:
    int maxSumBST(TreeNode* root) {
        maxSum = 0;
        dfs(root);
        return maxSum;
    }
};
