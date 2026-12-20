#include <string>
#include <vector>
using namespace std;

class Codec {
public:
    string serialize(TreeNode* root) {
        size_t i = 0;
        vector<TreeNode*> queue{root};  // the queue holds nodes and gaps; out gets one token for each
        vector<string> out;
        while (i < queue.size()) {
            TreeNode* node = queue[i];
            i++;
            if (node == nullptr) {
                out.push_back("#");
            } else {
                queue.push_back(node->left);
                queue.push_back(node->right);
                out.push_back(to_string(node->val));
            }
        }
        string joined;
        for (size_t k = 0; k < out.size(); k++) {
            if (k > 0) joined += ',';
            joined += out[k];
        }
        return joined;
    }

    TreeNode* deserialize(string data) {
        vector<string> tokens;
        size_t start = 0;
        while (true) {
            size_t comma = data.find(',', start);
            tokens.push_back(data.substr(start, comma == string::npos ? string::npos : comma - start));
            if (comma == string::npos) break;
            start = comma + 1;
        }
        if (tokens[0] == "#") return nullptr;
        TreeNode* root = new TreeNode(stoi(tokens[0]));
        vector<TreeNode*> queue{root};
        size_t pos = 1;
        size_t i = 0;
        while (i < queue.size()) {
            TreeNode* node = queue[i];
            i++;
            string left = tokens[pos];
            pos++;
            if (left != "#") {
                node->left = new TreeNode(stoi(left));
                queue.push_back(node->left);
            }
            string right = tokens[pos];
            pos++;
            if (right != "#") {
                node->right = new TreeNode(stoi(right));
                queue.push_back(node->right);
            }
        }
        return root;
    }
};
