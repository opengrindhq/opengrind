#include <unordered_map>
#include <utility>
using namespace std;

class Solution {
public:
    bool isCousins(TreeNode* root, int x, int y) {
        // Value -> (depth, parent's value). The root's parent is -1, which no node holds.
        unordered_map<int, pair<int, int>> found;
        walk(root, -1, 0, x, y, found);
        pair<int, int> a = found[x];
        pair<int, int> b = found[y];
        return a.first == b.first && a.second != b.second;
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
        walk(node->left, node->val, depth + 1, x, y, found);
        walk(node->right, node->val, depth + 1, x, y, found);
    }
};
