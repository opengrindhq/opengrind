#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* constructCompleteTree(vector<int>& values) {
        int n = values.size();
        TreeNode* root = new TreeNode(values[0]);
        for (int k = 1; k < n; k++) {
            TreeNode* child = new TreeNode(values[k]);
            // Read the tree level by level until a node has room.
            queue<TreeNode*> queue;
            queue.push(root);
            while (!queue.empty()) {
                TreeNode* node = queue.front();
                queue.pop();
                if (!node->left) {
                    node->left = child;
                    break;
                }
                if (!node->right) {
                    node->right = child;
                    break;
                }
                queue.push(node->left);
                queue.push(node->right);
            }
        }
        return root;
    }
};
