#include <stack>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findMode(TreeNode* root) {
        vector<int> modes;
        int best = 0;
        int count = 0;
        int prev = 0;
        bool started = false;
        stack<TreeNode*> pending;
        TreeNode* node = root;
        while (!pending.empty() || node != nullptr) {
            while (node != nullptr) {
                pending.push(node);
                node = node->left;
            }
            TreeNode* current = pending.top();
            pending.pop();
            int value = current->val;
            if (started && value == prev) {
                count++;
            } else {
                prev = value;
                count = 1;
                started = true;
            }
            if (count > best) {
                best = count;
                modes.clear();
                modes.push_back(value);
            } else if (count == best) {
                modes.push_back(value);
            }
            node = current->right;
        }
        return modes;
    }
};
