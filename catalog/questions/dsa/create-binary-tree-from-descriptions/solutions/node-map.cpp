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
            int parent = d[0], child = d[1], isLeft = d[2];
            TreeNode* p = nodeFor(parent);
            TreeNode* c = nodeFor(child);
            if (isLeft == 1) {
                p->left = c;
            } else {
                p->right = c;
            }
            hasParent.insert(child);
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
