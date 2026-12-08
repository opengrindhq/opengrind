#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string treeToString(TreeNode* root) {
        // A null node means the item is plain text; a real node is written out in its place.
        struct Item {
            TreeNode* node;
            string text;
        };
        vector<Item> todo = {{root, ""}};
        string out;
        while (!todo.empty()) {
            Item item = todo.back();
            todo.pop_back();
            if (item.node == nullptr) {
                out += item.text;
                continue;
            }
            out += to_string(item.node->val);
            vector<Item> parts;
            if (item.node->left != nullptr) {
                parts.push_back({nullptr, "("});
                parts.push_back({item.node->left, ""});
                parts.push_back({nullptr, ")"});
            } else if (item.node->right != nullptr) {
                parts.push_back({nullptr, "()"});
            }
            if (item.node->right != nullptr) {
                parts.push_back({nullptr, "("});
                parts.push_back({item.node->right, ""});
                parts.push_back({nullptr, ")"});
            }
            for (auto it = parts.rbegin(); it != parts.rend(); ++it) todo.push_back(*it);
        }
        return out;
    }
};
