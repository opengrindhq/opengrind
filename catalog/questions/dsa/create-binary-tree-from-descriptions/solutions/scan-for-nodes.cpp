#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* createBinaryTree(vector<vector<int>>& descriptions) {
        vector<TreeNode*> nodes;  // every node built so far, in the order they were made
        vector<int> children;
        auto find = [&](int value) {
            for (size_t i = 0; i < nodes.size(); i++) {
                if (nodes[i]->val == value) {
                    return nodes[i];
                }
            }
            TreeNode* node = new TreeNode(value, nullptr, nullptr);
            nodes.push_back(node);
            return node;
        };
        for (const auto& d : descriptions) {
            int parent = d[0], child = d[1], isLeft = d[2];
            TreeNode* p = find(parent);
            TreeNode* c = find(child);
            if (isLeft == 1) {
                p->left = c;
            } else {
                p->right = c;
            }
            children.push_back(child);
        }
        // The root is the one value that never appears as a child.
        for (TreeNode* node : nodes) {
            if (std::find(children.begin(), children.end(), node->val) == children.end()) {
                return node;
            }
        }
        return nullptr;
    }
};
