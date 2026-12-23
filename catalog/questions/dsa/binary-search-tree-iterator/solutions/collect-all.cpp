#include <vector>
using namespace std;

class BSTIterator {
    // One in-order walk, kept as a list. In a search tree this list is already ascending.
    vector<int> values;
    int pos = 0;

public:
    BSTIterator(TreeNode* root) {
        vector<TreeNode*> stack;
        TreeNode* node = root;
        while (!stack.empty() || node != nullptr) {
            while (node != nullptr) {
                stack.push_back(node);
                node = node->left;
            }
            TreeNode* current = stack.back();
            stack.pop_back();
            values.push_back(current->val);
            node = current->right;
        }
    }

    int next() {
        pos++;
        return values[pos - 1];
    }

    bool hasNext() {
        return pos < (int) values.size();
    }
};
