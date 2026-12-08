#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> levelOrder(Node* root) {
        vector<vector<int>> levels;
        if (!root) return levels;
        queue<Node*> pending;
        pending.push(root);
        while (!pending.empty()) {
            int size = pending.size();
            vector<int> level;
            for (int i = 0; i < size; i++) {
                Node* node = pending.front();
                pending.pop();
                level.push_back(node->val);
                for (Node* child : node->children) pending.push(child);
            }
            levels.push_back(level);
        }
        return levels;
    }
};
