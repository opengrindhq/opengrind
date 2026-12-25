#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestFromLeaf(TreeNode* root) {
        vector<string> words;
        vector<pair<TreeNode*, string>> stack = {{root, ""}};
        while (!stack.empty()) {
            TreeNode* node = stack.back().first;
            string above = stack.back().second;
            stack.pop_back();
            string path = above + (char)('a' + node->val);
            if (!node->left && !node->right) {
                words.push_back(string(path.rbegin(), path.rend()));
            }
            if (node->left) stack.push_back({node->left, path});
            if (node->right) stack.push_back({node->right, path});
        }
        return *min_element(words.begin(), words.end());
    }
};
