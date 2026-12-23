#include <vector>
using namespace std;

class Solution {
    bool walk(TreeNode* node, TreeNode* goal, vector<TreeNode*>& path) {
        if (!node) return false;
        path.push_back(node);
        if (node == goal || walk(node->left, goal, path) || walk(node->right, goal, path)) return true;
        path.pop_back();
        return false;
    }

    vector<TreeNode*> rootPath(TreeNode* root, TreeNode* goal) {
        vector<TreeNode*> path;
        walk(root, goal, path);
        return path;
    }

public:
    vector<int> distanceK(TreeNode* root, TreeNode* target, int k) {
        vector<TreeNode*> targetPath = rootPath(root, target);
        vector<int> answer;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            vector<TreeNode*> path = rootPath(root, node);
            size_t shared = 0;
            while (shared < path.size() && shared < targetPath.size()
                   && path[shared] == targetPath[shared]) {
                shared++;
            }
            // The paths split after their last shared node, path[shared - 1].
            int up = targetPath.size() - shared;  // edges from target up to that node
            int down = path.size() - shared;      // edges from there down to node
            int distance = up + down;
            if (distance == k) answer.push_back(node->val);
            for (TreeNode* child : {node->left, node->right}) {
                if (child) stack.push_back(child);
            }
        }
        return answer;
    }
};
