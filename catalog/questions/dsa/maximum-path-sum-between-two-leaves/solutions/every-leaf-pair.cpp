#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPathSumBetweenLeaves(TreeNode* root) {
        // paths: for each leaf, its root path, the nodes from the root down to it.
        vector<vector<TreeNode*>> paths;
        vector<TreeNode*> trail;
        walk(root, trail, paths);
        int best = -1;
        for (size_t i = 0; i < paths.size(); i++) {
            for (size_t j = i + 1; j < paths.size(); j++) {
                const vector<TreeNode*>& a = paths[i];
                const vector<TreeNode*>& b = paths[j];
                size_t k = 0;
                while (k < min(a.size(), b.size()) && a[k] == b[k]) {
                    k++;
                }
                // top: the lowest node both root paths share. It is the highest node on the path between the leaves.
                TreeNode* top = a[k - 1];
                int total = top->val;
                for (size_t m = k; m < a.size(); m++) {
                    total += a[m]->val;
                }
                for (size_t m = k; m < b.size(); m++) {
                    total += b[m]->val;
                }
                best = max(best, total);
            }
        }
        return best;
    }

private:
    void walk(TreeNode* node, vector<TreeNode*>& trail, vector<vector<TreeNode*>>& paths) {
        trail.push_back(node);
        if (node->left == nullptr && node->right == nullptr) {
            paths.push_back(trail);
        } else {
            if (node->left != nullptr) {
                walk(node->left, trail, paths);
            }
            if (node->right != nullptr) {
                walk(node->right, trail, paths);
            }
        }
        trail.pop_back();
    }
};
