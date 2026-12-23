#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    pair<int, char> findParent(TreeNode* root, int child) {
        // Search the whole tree for the node whose child is `child`.
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node->left != nullptr && node->left->val == child) return {node->val, 'L'};
            if (node->right != nullptr && node->right->val == child) return {node->val, 'R'};
            if (node->left != nullptr) stack.push_back(node->left);
            if (node->right != nullptr) stack.push_back(node->right);
        }
        return {-1, '?'};  // never reached: the value is in the tree
    }

    string pathFromRoot(TreeNode* root, int value) {
        string letters;
        while (value != root->val) {
            pair<int, char> found = findParent(root, value);
            value = found.first;
            letters += found.second;
        }
        reverse(letters.begin(), letters.end());
        return letters;
    }

public:
    string getDirections(TreeNode* root, int startValue, int destValue) {
        string up = pathFromRoot(root, startValue);
        string down = pathFromRoot(root, destValue);
        // The moves both paths begin with: down to the last node they share.
        size_t common = 0;
        while (common < min(up.size(), down.size()) && up[common] == down[common]) {
            common++;
        }
        string walk = string(up.size() - common, 'U') + down.substr(common);
        return walk;
    }
};
