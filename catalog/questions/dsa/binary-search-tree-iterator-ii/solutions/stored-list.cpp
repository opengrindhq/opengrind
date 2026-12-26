#include <stack>
#include <vector>
using namespace std;

class BSTIterator {
    vector<int> values;
    int pos;

public:
    BSTIterator(TreeNode* root) : pos(-1) {
        stack<TreeNode*> st;
        TreeNode* node = root;
        while (!st.empty() || node) {
            while (node) {
                st.push(node);
                node = node->left;
            }
            TreeNode* current = st.top();
            st.pop();
            values.push_back(current->val);
            node = current->right;
        }
    }

    bool hasNext() {
        return pos + 1 < (int)values.size();
    }

    int next() {
        return values[++pos];
    }

    bool hasPrev() {
        return pos >= 1;
    }

    int prev() {
        return values[--pos];
    }
};
