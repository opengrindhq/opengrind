#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countTurns(TreeNode* root, int source, int destination) {
        unordered_map<int, int> parent;
        unordered_map<int, char> side;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node->left) {
                parent[node->left->val] = node->val;
                side[node->left->val] = 'L';
                stack.push_back(node->left);
            }
            if (node->right) {
                parent[node->right->val] = node->val;
                side[node->right->val] = 'R';
                stack.push_back(node->right);
            }
        }

        // Every node from source up to the root, source included.
        int value = source;
        unordered_set<int> aboveSource = {value};
        while (parent.count(value)) {
            value = parent[value];
            aboveSource.insert(value);
        }

        // Climb from destination to the first node that is also above source.
        int meet = destination;
        vector<char> destLabels;
        while (!aboveSource.count(meet)) {
            char label = side[meet];
            meet = parent[meet];
            destLabels.push_back(label);
        }

        value = source;
        vector<char> sourceLabels;
        while (value != meet) {
            char label = side[value];
            value = parent[value];
            sourceLabels.push_back(label);
        }

        // The path climbs with sourceLabels, then goes down with destLabels reversed.
        vector<char> path = sourceLabels;
        path.insert(path.end(), destLabels.rbegin(), destLabels.rend());
        int turns = 0;
        for (size_t i = 1; i < path.size(); i++) {
            char before = path[i - 1];
            char after = path[i];
            if (before != after) turns++;
        }
        return turns;
    }
};
