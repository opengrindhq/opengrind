#include <unordered_map>
#include <utility>
using namespace std;

class Solution {
public:
    bool isCousins(TreeNode* root, int x, int y) {
        // Value -> (depth, parent's value). The root's parent is -1, which no node holds.
        unordered_map<int, pair<int, int>> found;
        walk(root, -1, 0, x, y, found);
        auto [depthX, parentX] = found[x];
        auto [depthY, parentY] = found[y];
        return depthX == depthY && parentX != parentY;
    }

private:
    void walk(TreeNode* node, int parent, int depth, int x, int y,
              unordered_map<int, pair<int, int>>& found) {
        if (node == nullptr) {
            return;
        }
        if (node->val == x || node->val == y) {
            found[node->val] = {depth, parent};
        }
        int childDepth = depth + 1;
        walk(node->left, node->val, childDepth, x, y, found);
        walk(node->right, node->val, childDepth, x, y, found);
    }
};
