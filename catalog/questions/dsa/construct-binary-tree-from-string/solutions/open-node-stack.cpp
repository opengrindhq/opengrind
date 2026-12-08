#include <cctype>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* treeFromString(string s) {
        TreeNode* root = nullptr;
        // Each open node, with how many of its child slots are already used (an empty pair counts as one).
        vector<pair<TreeNode*, int>> stack;
        size_t i = 0, n = s.size();
        while (i < n) {
            char c = s[i];
            if (c == '(') {
                if (i + 1 < n && s[i + 1] == ')') {
                    stack.back().second++;
                    i += 2;
                } else {
                    i++;
                }
            } else if (c == ')') {
                stack.pop_back();
                i++;
            } else {
                size_t j = (c == '-') ? i + 1 : i;
                while (j < n && isdigit((unsigned char)s[j])) j++;
                TreeNode* node = new TreeNode(stoi(s.substr(i, j - i)), nullptr, nullptr);
                if (stack.empty()) {
                    root = node;
                } else {
                    auto& parent = stack.back();
                    if (parent.second == 0) parent.first->left = node;
                    else parent.first->right = node;
                    parent.second++;
                }
                stack.push_back({node, 0});
                i = j;
            }
        }
        return root;
    }
};
