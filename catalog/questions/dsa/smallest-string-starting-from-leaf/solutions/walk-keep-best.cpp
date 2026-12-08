#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestFromLeaf(TreeNode* root) {
        string best;
        // letters[d] is the letter of the node at depth d on the path being walked.
        vector<int> letters;
        vector<pair<TreeNode*, int>> stack = {{root, 0}};
        while (!stack.empty()) {
            TreeNode* node = stack.back().first;
            int depth = stack.back().second;
            stack.pop_back();
            if (depth == (int)letters.size()) {
                letters.push_back(node->val);
            } else {
                letters[depth] = node->val;
            }
            if (!node->left && !node->right) {
                string word;
                for (int d = depth; d >= 0; d--) {
                    word.push_back('a' + letters[d]);
                }
                if (best.empty() || word < best) {
                    best = word;
                }
            }
            if (node->right) stack.push_back({node->right, depth + 1});
            if (node->left) stack.push_back({node->left, depth + 1});
        }
        return best;
    }
};
