#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    pair<int, char> findParent(TreeNode* root, int child) {
        // Search from the root, level by level, for the node whose child is `child`.
        vector<TreeNode*> nodes = {root};
        for (size_t i = 0; i < nodes.size(); i++) {
            TreeNode* node = nodes[i];
            if (node->left) {
                if (node->left->val == child) return {node->val, 'L'};
                nodes.push_back(node->left);
            }
            if (node->right) {
                if (node->right->val == child) return {node->val, 'R'};
                nodes.push_back(node->right);
            }
        }
        return {0, '?'};  // never reached: the value is in the tree
    }

    vector<char> climbToRoot(TreeNode* root, int value) {
        vector<char> labels;
        while (value != root->val) {
            pair<int, char> found = findParent(root, value);
            value = found.first;
            labels.push_back(found.second);
        }
        return labels;
    }

public:
    int countTurns(TreeNode* root, int source, int destination) {
        vector<char> sourceLabels = climbToRoot(root, source);
        vector<char> destLabels = climbToRoot(root, destination);

        // Both climbs end with the same labels once they are on the same nodes. Count those.
        size_t shared = 0;
        while (shared < min(sourceLabels.size(), destLabels.size()) &&
               sourceLabels[sourceLabels.size() - 1 - shared] == destLabels[destLabels.size() - 1 - shared]) {
            shared++;
        }

        // The path climbs from source, then goes down to destination, without the shared part.
        vector<char> path(sourceLabels.begin(), sourceLabels.end() - shared);
        vector<char> goingDown(destLabels.begin(), destLabels.end() - shared);
        path.insert(path.end(), goingDown.rbegin(), goingDown.rend());
        int turns = 0;
        for (size_t i = 1; i < path.size(); i++) {
            if (path[i] != path[i - 1]) turns++;
        }
        return turns;
    }
};
