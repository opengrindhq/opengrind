#include <vector>
using namespace std;

class Solution {
public:
    vector<int> subtreeSums(TreeNode* root) {
        if (root == nullptr) return {};
        vector<TreeNode*> nodes = {root};
        vector<int> parent = {-1};
        for (size_t i = 0; i < nodes.size(); i++) {
            TreeNode* node = nodes[i];
            if (node->left != nullptr) {
                nodes.push_back(node->left);
                parent.push_back((int)i);
            }
            if (node->right != nullptr) {
                nodes.push_back(node->right);
                parent.push_back((int)i);
            }
        }
        vector<int> sums;
        for (TreeNode* node : nodes) sums.push_back(node->val);
        for (int i = (int)nodes.size() - 1; i > 0; i--) {
            sums[parent[i]] += sums[i];
        }
        return sums;
    }
};
