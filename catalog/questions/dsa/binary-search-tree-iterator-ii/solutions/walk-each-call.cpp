#include <stack>
#include <vector>
using namespace std;

class BSTIterator {
    TreeNode* root;
    int pos;

    vector<int> _values() {
        vector<int> out;
        stack<TreeNode*> st;
        TreeNode* node = root;
        while (!st.empty() || node) {
            while (node) {
                st.push(node);
                node = node->left;
            }
            TreeNode* current = st.top();
            st.pop();
            out.push_back(current->val);
            node = current->right;
        }
        return out;
    }

public:
    BSTIterator(TreeNode* root) : root(root), pos(-1) {}

    bool hasNext() {
        vector<int> values = _values();
        return pos + 1 < (int)values.size();
    }

    int next() {
        pos += 1;
        vector<int> values = _values();
        return values[pos];
    }

    bool hasPrev() {
        return pos >= 1;
    }

    int prev() {
        pos -= 1;
        vector<int> values = _values();
        return values[pos];
    }
};
