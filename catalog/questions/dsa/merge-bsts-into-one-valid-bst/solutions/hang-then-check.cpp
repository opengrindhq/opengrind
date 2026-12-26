#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* canMerge(vector<TreeNode*>& trees) {
        int n = trees.size();
        unordered_map<int, int> rootOf;
        for (int i = 0; i < n; i++) rootOf[trees[i]->val] = i;

        unordered_map<int, int> attached;
        vector<pair<TreeNode*, int>> attachments;
        long long total = 0;
        for (int i = 0; i < n; i++) {
            vector<TreeNode*> stack;
            stack.push_back(trees[i]);
            while (!stack.empty()) {
                TreeNode* node = stack.back();
                stack.pop_back();
                total++;
                if (!node->left && !node->right && node != trees[i]) {
                    unordered_map<int, int>::iterator it = rootOf.find(node->val);
                    if (it != rootOf.end()) {
                        int match = it->second;
                        attachments.push_back(make_pair(node, match));
                        attached[node->val]++;
                    }
                }
                if (node->left) stack.push_back(node->left);
                if (node->right) stack.push_back(node->right);
            }
        }
        for (unordered_map<int, int>::iterator it = attached.begin(); it != attached.end(); ++it) {
            if (it->second > 1) return nullptr;
        }
        vector<int> finals;
        for (int i = 0; i < n; i++) {
            if (!attached.count(trees[i]->val)) finals.push_back(i);
        }
        if (finals.size() != 1) return nullptr;

        for (size_t k = 0; k < attachments.size(); k++) {
            TreeNode* leaf = attachments[k].first;
            TreeNode* other = trees[attachments[k].second];
            leaf->left = other->left;
            leaf->right = other->right;
        }

        TreeNode* root = trees[finals[0]];
        long long seen = 0;
        bool hasPrev = false;
        int prev = 0;
        vector<TreeNode*> stack;
        TreeNode* node = root;
        while (node || !stack.empty()) {
            while (node) {
                stack.push_back(node);
                node = node->left;
            }
            node = stack.back();
            stack.pop_back();
            if (hasPrev && node->val <= prev) return nullptr;
            hasPrev = true;
            prev = node->val;
            seen++;
            node = node->right;
        }
        return seen == total - (long long)(n - 1) ? root : nullptr;
    }
};
