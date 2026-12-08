#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* createBinaryTree(vector<vector<int>>& descriptions) {
        unordered_map<int, TreeNode*> nodes;
        unordered_set<int> hasParent;
        auto nodeFor = [&](int value) {
            auto it = nodes.find(value);
            if (it != nodes.end()) {
                return it->second;
            }
            TreeNode* node = new TreeNode(value, nullptr, nullptr);
            nodes[value] = node;
            return node;
        };
        for (const auto& d : descriptions) {
            TreeNode* p = nodeFor(d[0]);
            TreeNode* c = nodeFor(d[1]);
            if (d[2] == 1) {
                p->left = c;
            } else {
                p->right = c;
            }
            hasParent.insert(d[1]);
        }
        // The root is the one value that never appears as a child.
        for (const auto& [value, node] : nodes) {
            if (!hasParent.count(value)) {
                return node;
            }
        }
        return nullptr;
    }
};
