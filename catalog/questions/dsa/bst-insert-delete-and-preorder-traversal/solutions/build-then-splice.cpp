#include <vector>
#include <stack>
using namespace std;

struct BNode {
    int val;
    BNode* left;
    BNode* right;
    BNode(int v) : val(v), left(nullptr), right(nullptr) {}
};

class Solution {
public:
    vector<int> preorderAfterDelete(vector<int>& values, int target) {
        BNode* root = nullptr;
        for (int v : values) {
            BNode* node = new BNode(v);
            if (!root) {
                root = node;
                continue;
            }
            BNode* cur = root;
            while (true) {
                if (v < cur->val) {
                    if (!cur->left) { cur->left = node; break; }
                    cur = cur->left;
                } else {
                    if (!cur->right) { cur->right = node; break; }
                    cur = cur->right;
                }
            }
        }
        BNode* parent = nullptr;
        BNode* cur = root;
        while (cur->val != target) {
            parent = cur;
            cur = target < cur->val ? cur->left : cur->right;
        }
        BNode* replacement;
        if (!cur->left || !cur->right) {
            replacement = cur->left ? cur->left : cur->right;
        } else {
            BNode* up = cur;
            BNode* s = cur->right;
            while (s->left) {
                up = s;
                s = s->left;
            }
            if (up == cur) {
                s->left = cur->left;
            } else {
                up->left = s->right;
                s->left = cur->left;
                s->right = cur->right;
            }
            replacement = s;
        }
        if (!parent) root = replacement;
        else if (parent->left == cur) parent->left = replacement;
        else parent->right = replacement;
        vector<int> out;
        stack<BNode*> st;
        if (root) st.push(root);
        while (!st.empty()) {
            BNode* n = st.top();
            st.pop();
            out.push_back(n->val);
            if (n->right) st.push(n->right);
            if (n->left) st.push(n->left);
        }
        return out;
    }
};
