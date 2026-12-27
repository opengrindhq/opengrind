#include <algorithm>
#include <stack>
#include <vector>
using namespace std;

class Solution {
public:
    int inorderSuccessor(TreeNode* root, int target) {
        vector<int> order;
        stack<TreeNode*> pending;
        TreeNode* node = root;
        while (!pending.empty() || node != nullptr) {
            while (node != nullptr) {
                pending.push(node);
                node = node->left;
            }
            TreeNode* visited = pending.top();
            pending.pop();
            order.push_back(visited->val);
            node = visited->right;
        }
        int i = find(order.begin(), order.end(), target) - order.begin();
        return i + 1 < (int)order.size() ? order[i + 1] : -1;
    }
};
