#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestZigZag(TreeNode* root) {
        if (root == nullptr) return 0;
        int best = 0;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* start = stack.back();
            stack.pop_back();
            int goLeft = walk(start, true);
            int goRight = walk(start, false);
            best = max(best, max(goLeft, goRight));
            if (start->left) stack.push_back(start->left);
            if (start->right) stack.push_back(start->right);
        }
        return best;
    }

private:
    // Counts the steps of the zigzag that leaves node towards one side, until the next side has no child.
    int walk(TreeNode* node, bool toLeft) {
        int steps = 0;
        while (true) {
            TreeNode* child = toLeft ? node->left : node->right;
            if (child == nullptr) return steps;
            node = child;
            steps++;
            toLeft = !toLeft;
        }
    }
};
