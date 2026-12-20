#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool isSubtree(TreeNode* root, TreeNode* subRoot) {
        vector<TreeNode*> nodes;
        if (root != nullptr) {
            nodes.push_back(root);
        }
        while (!nodes.empty()) {
            TreeNode* start = nodes.back();
            nodes.pop_back();
            if (same(start, subRoot)) {
                return true;
            }
            for (TreeNode* child : {start->left, start->right}) {
                if (child != nullptr) {
                    nodes.push_back(child);
                }
            }
        }
        return false;
    }

private:
    bool same(TreeNode* start, TreeNode* sub) {
        vector<pair<TreeNode*, TreeNode*>> waiting;
        waiting.push_back(make_pair(start, sub));
        while (!waiting.empty()) {
            TreeNode* x = waiting.back().first;
            TreeNode* y = waiting.back().second;
            waiting.pop_back();
            if (x == nullptr || y == nullptr) {
                if (x != y) {
                    return false;
                }
                continue;
            }
            if (x->val != y->val) {
                return false;
            }
            waiting.push_back(make_pair(x->left, y->left));
            waiting.push_back(make_pair(x->right, y->right));
        }
        return true;
    }
};
