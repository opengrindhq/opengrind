#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> binaryTreePaths(TreeNode* root) {
        vector<string> paths;
        vector<string> values;
        if (root != nullptr) {
            walk(root, values, paths);
        }
        return paths;
    }

    void walk(TreeNode* node, vector<string>& values, vector<string>& paths) {
        values.push_back(to_string(node->val));
        if (node->left == nullptr && node->right == nullptr) {
            string joined;
            for (size_t i = 0; i < values.size(); i++) {
                if (i > 0) joined += "->";
                joined += values[i];
            }
            paths.push_back(joined);
        } else {
            if (node->left != nullptr) walk(node->left, values, paths);
            if (node->right != nullptr) walk(node->right, values, paths);
        }
        values.pop_back();
    }
};
