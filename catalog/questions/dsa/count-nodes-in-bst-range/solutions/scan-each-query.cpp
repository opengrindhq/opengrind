#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countInRange(TreeNode* root, vector<int>& lows, vector<int>& highs) {
        vector<int> out;
        for (size_t i = 0; i < lows.size(); i++) {
            int low = lows[i], high = highs[i];
            int count = 0;
            // Look at every node, in any order.
            vector<TreeNode*> stack = {root};
            while (!stack.empty()) {
                TreeNode* node = stack.back();
                stack.pop_back();
                if (node == nullptr) continue;
                if (low <= node->val && node->val <= high) count++;
                stack.push_back(node->left);
                stack.push_back(node->right);
            }
            out.push_back(count);
        }
        return out;
    }
};
