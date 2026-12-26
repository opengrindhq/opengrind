#include <algorithm>
#include <optional>
#include <vector>
using namespace std;

class Solution {
public:
    int maxBetween(TreeNode* root, int x, int y) {
        int low = min(x, y), high = max(x, y);
        optional<int> best;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node == nullptr) continue;
            int value = node->val;
            if (low <= value && value <= high && (!best || value > *best)) best = value;
            stack.push_back(node->left);
            stack.push_back(node->right);
        }
        return *best;
    }
};
