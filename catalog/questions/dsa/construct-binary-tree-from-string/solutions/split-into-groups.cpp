#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* treeFromString(string s) {
        return build(s);
    }

private:
    // Builds the subtree that text describes.
    TreeNode* build(const string& text) {
        if (text.empty()) return nullptr;
        size_t valueEnd = text.size();
        vector<string> groups;  // The text inside each outer pair, left side first.
        int depth = 0;
        size_t start = 0;
        for (size_t k = 0; k < text.size(); k++) {
            char c = text[k];
            if (c == '(') {
                if (depth == 0) {
                    if (groups.empty()) valueEnd = k;
                    start = k + 1;
                }
                depth++;
            } else if (c == ')') {
                depth--;
                // Back to depth 0: this parenthesis matches the one that opened the group.
                if (depth == 0) groups.push_back(text.substr(start, k - start));
            }
        }
        TreeNode* node = new TreeNode(stoi(text.substr(0, valueEnd)), nullptr, nullptr);
        for (size_t g = 0; g < groups.size(); g++) {
            string side = g == 0 ? "left" : "right";
            TreeNode* child = build(groups[g]);
            if (side == "left") node->left = child;
            else node->right = child;
        }
        return node;
    }
};
