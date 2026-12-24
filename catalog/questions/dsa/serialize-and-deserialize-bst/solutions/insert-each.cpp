#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Codec {
public:
    string serialize(TreeNode* root) {
        vector<TreeNode*> stack;
        if (root) stack.push_back(root);
        string out;
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node->right) stack.push_back(node->right);
            if (node->left) stack.push_back(node->left);
            if (!out.empty()) out += ' ';
            out += to_string(node->val);
        }
        return out;
    }

    TreeNode* deserialize(string data) {
        // Insert each value by walking down from the root. Correct, but a long path costs a walk each time.
        vector<int> values;
        stringstream in(data);
        int x;
        while (in >> x) values.push_back(x);
        TreeNode* root = nullptr;
        for (int v : values) {
            if (!root) {
                root = new TreeNode(v);
                continue;
            }
            TreeNode* cur = root;
            while (true) {
                if (v < cur->val) {
                    if (!cur->left) {
                        cur->left = new TreeNode(v);
                        break;
                    }
                    cur = cur->left;
                } else {
                    if (!cur->right) {
                        cur->right = new TreeNode(v);
                        break;
                    }
                    cur = cur->right;
                }
            }
        }
        return root;
    }
};
