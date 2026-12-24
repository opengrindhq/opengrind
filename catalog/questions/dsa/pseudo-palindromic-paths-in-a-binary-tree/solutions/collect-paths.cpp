#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int pseudoPalindromicPaths(TreeNode* root) {
        int count = 0;
        // Each entry is a node and the digits above it.
        vector<pair<TreeNode*, vector<int>>> stack;
        stack.push_back(make_pair(root, vector<int>()));
        while (!stack.empty()) {
            TreeNode* node = stack.back().first;
            vector<int> path = stack.back().second;  // a new copy at every node
            stack.pop_back();
            path.push_back(node->val);
            if (node->left == nullptr && node->right == nullptr) {
                vector<int> oddDigits;
                for (int d = 1; d <= 9; d++) {
                    if (std::count(path.begin(), path.end(), d) % 2 == 1) oddDigits.push_back(d);
                }
                if (oddDigits.size() <= 1) count++;
            } else {
                if (node->left != nullptr) stack.push_back(make_pair(node->left, path));
                if (node->right != nullptr) stack.push_back(make_pair(node->right, path));
            }
        }
        return count;
    }
};
