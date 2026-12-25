#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getAllElements(TreeNode* root1, TreeNode* root2) {
        vector<int> values;
        for (TreeNode* root : {root1, root2}) {
            vector<TreeNode*> stack;
            if (root) stack.push_back(root);
            while (!stack.empty()) {
                TreeNode* node = stack.back();
                stack.pop_back();
                values.push_back(node->val);
                if (node->left) stack.push_back(node->left);
                if (node->right) stack.push_back(node->right);
            }
        }
        sort(values.begin(), values.end());
        return values;
    }
};
