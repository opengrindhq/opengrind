#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Codec {
public:
    string serialize(TreeNode* root) {
        string out;
        vector<TreeNode*> queue{root};
        for (size_t i = 0; i < queue.size(); i++) {
            TreeNode* node = queue[i];
            if (i > 0) out += ',';
            if (!node) {
                out += '#';
                continue;
            }
            out += to_string(node->val);
            queue.push_back(node->left);
            queue.push_back(node->right);
        }
        return out;
    }

    TreeNode* deserialize(string data) {
        stringstream in(data);
        string token;
        getline(in, token, ',');
        if (token == "#") return nullptr;
        TreeNode* root = new TreeNode(stoi(token));
        vector<TreeNode*> queue{root};
        for (size_t i = 0; i < queue.size(); i++) {
            TreeNode* node = queue[i];
            getline(in, token, ',');
            if (token != "#") {
                node->left = new TreeNode(stoi(token));
                queue.push_back(node->left);
            }
            getline(in, token, ',');
            if (token != "#") {
                node->right = new TreeNode(stoi(token));
                queue.push_back(node->right);
            }
        }
        return root;
    }
};
