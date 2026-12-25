#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getAllElements(TreeNode* root1, TreeNode* root2) {
        vector<int> first = inOrder(root1);
        vector<int> second = inOrder(root2);
        vector<int> out;
        out.reserve(first.size() + second.size());
        size_t i = 0, j = 0;
        while (i < first.size() && j < second.size()) {
            if (first[i] <= second[j]) out.push_back(first[i++]);
            else out.push_back(second[j++]);
        }
        while (i < first.size()) out.push_back(first[i++]);
        while (j < second.size()) out.push_back(second[j++]);
        return out;
    }

private:
    // The values of one tree, smallest first, walked with an explicit stack.
    vector<int> inOrder(TreeNode* root) {
        vector<int> values;
        vector<TreeNode*> stack;
        TreeNode* node = root;
        while (node || !stack.empty()) {
            while (node) {
                stack.push_back(node);
                node = node->left;
            }
            TreeNode* top = stack.back();
            stack.pop_back();
            values.push_back(top->val);
            node = top->right;
        }
        return values;
    }
};
