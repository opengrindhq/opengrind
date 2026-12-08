#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestZigZag(TreeNode* root) {
        if (root == nullptr) {
            return 0;
        }
        // Parents come before their children in this order, so reading it backwards visits children first.
        vector<TreeNode*> order;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            order.push_back(node);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        // leftLen: the longest zigzag that starts at the node with a left step. rightLen is the mirror.
        unordered_map<TreeNode*, int> leftLen, rightLen;
        int best = 0;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i];
            leftLen[node] = node->left ? 1 + rightLen[node->left] : 0;
            rightLen[node] = node->right ? 1 + leftLen[node->right] : 0;
            best = max(best, max(leftLen[node], rightLen[node]));
        }
        return best;
    }
};
