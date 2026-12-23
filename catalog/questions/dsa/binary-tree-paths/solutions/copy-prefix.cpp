#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> binaryTreePaths(TreeNode* root) {
        vector<string> paths;
        if (root != nullptr) {
            walk(root, "", paths);
        }
        return paths;
    }

    // soFar is empty only at the root.
    void walk(TreeNode* node, const string& soFar, vector<string>& paths) {
        string here = soFar.empty() ? to_string(node->val) : soFar + "->" + to_string(node->val);
        if (node->left == nullptr && node->right == nullptr) {
            paths.push_back(here);
            return;
        }
        if (node->left != nullptr) walk(node->left, here, paths);
        if (node->right != nullptr) walk(node->right, here, paths);
    }
};
