#include <vector>
using namespace std;

static vector<TreeNode*> buildTrees(int low, int high) {
    // An empty range gives one empty tree, so a missing child is allowed.
    if (low > high) return {nullptr};
    vector<TreeNode*> trees;
    for (int root = low; root <= high; root++) {
        vector<TreeNode*> lefts = buildTrees(low, root - 1);
        vector<TreeNode*> rights = buildTrees(root + 1, high);
        for (TreeNode* left : lefts) {
            for (TreeNode* right : rights) {
                TreeNode* tree = new TreeNode(root, left, right);
                trees.push_back(tree);
            }
        }
    }
    return trees;
}

class Solution {
public:
    vector<TreeNode*> generateTrees(int n) {
        vector<TreeNode*> trees = buildTrees(1, n);
        return trees;
    }
};
