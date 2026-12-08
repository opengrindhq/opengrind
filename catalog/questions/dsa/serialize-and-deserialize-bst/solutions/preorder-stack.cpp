#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Codec {
public:
    string serialize(TreeNode* root) {
        string out;
        vector<TreeNode*> stack;
        if (root) stack.push_back(root);
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (!out.empty()) out += ' ';
            out += to_string(node->val);
            if (node->right) stack.push_back(node->right);
            if (node->left) stack.push_back(node->left);
        }
        return out;
    }

    TreeNode* deserialize(string data) {
        if (data.empty()) return nullptr;
        stringstream in(data);
        int first;
        in >> first;
        TreeNode* root = new TreeNode(first);
        vector<TreeNode*> stack{root};
        int v;
        while (in >> v) {
            TreeNode* node = new TreeNode(v);
            TreeNode* parent = nullptr;
            while (!stack.empty() && stack.back()->val < v) {
                parent = stack.back();
                stack.pop_back();
            }
            if (parent) parent->right = node;
            else stack.back()->left = node;
            stack.push_back(node);
        }
        return root;
    }
};
