#include <stack>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countTurns(TreeNode* root, int source, int destination) {
        unordered_map<int, int> parent;
        unordered_map<int, char> side;
        stack<TreeNode*> todo;
        todo.push(root);
        while (!todo.empty()) {
            TreeNode* node = todo.top();
            todo.pop();
            if (node->left) {
                parent[node->left->val] = node->val;
                side[node->left->val] = 'L';
                todo.push(node->left);
            }
            if (node->right) {
                parent[node->right->val] = node->val;
                side[node->right->val] = 'R';
                todo.push(node->right);
            }
        }
        unordered_set<int> aboveSource{source};
        int node = source;
        while (parent.count(node)) {
            node = parent[node];
            aboveSource.insert(node);
        }
        vector<char> destLabels;
        node = destination;
        while (!aboveSource.count(node)) {
            destLabels.push_back(side[node]);
            node = parent[node];
        }
        int meet = node;
        vector<char> path;
        node = source;
        while (node != meet) {
            path.push_back(side[node]);
            node = parent[node];
        }
        for (int i = (int)destLabels.size() - 1; i >= 0; i--) path.push_back(destLabels[i]);
        int turns = 0;
        for (size_t i = 1; i < path.size(); i++) {
            if (path[i] != path[i - 1]) turns++;
        }
        return turns;
    }
};
