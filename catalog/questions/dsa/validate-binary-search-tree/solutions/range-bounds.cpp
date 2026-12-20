#include <climits>
#include <vector>
using namespace std;

class Solution {
    // A node and the open range its value must fall strictly inside: above low, below high.
    struct Entry {
        TreeNode* node;
        long long low;
        long long high;
    };

public:
    bool isValidBst(TreeNode* root) {
        // 64-bit ends lie outside every 32-bit value, so they never clash with one.
        vector<Entry> stack = {{root, LLONG_MIN, LLONG_MAX}};
        while (!stack.empty()) {
            Entry entry = stack.back();
            stack.pop_back();
            TreeNode* node = entry.node;
            long long low = entry.low;
            long long high = entry.high;
            if (!(low < node->val && node->val < high)) return false;
            // Going left caps the range at this value; going right raises its floor to it.
            // The right child goes on first, so the left child comes off first.
            if (node->right != nullptr) stack.push_back({node->right, node->val, high});
            if (node->left != nullptr) stack.push_back({node->left, low, node->val});
        }
        return true;
    }
};
