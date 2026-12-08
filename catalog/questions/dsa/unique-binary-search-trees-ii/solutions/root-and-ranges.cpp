#include <vector>
using namespace std;

static vector<TreeNode*> buildTrees(int low, int high) {
    if (low > high) return {nullptr};
    vector<TreeNode*> trees;
    for (int root = low; root <= high; root++) {
        for (TreeNode* left : buildTrees(low, root - 1)) {
            for (TreeNode* right : buildTrees(root + 1, high)) {
                trees.push_back(new TreeNode(root, left, right));
            }
        }
    }
    return trees;
}

class Solution {
public:
    vector<TreeNode*> generateTrees(int n) {
        return buildTrees(1, n);
    }
};
