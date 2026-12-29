#include <vector>
using namespace std;

class Solution {
    vector<int> gather(Node* node) {
        if (node->children.empty()) return {node->val};
        vector<vector<int>> parts;
        for (Node* child : node->children) parts.push_back(gather(child));
        // Every value below this node is copied into a new list.
        vector<int> leaves;
        for (const vector<int>& part : parts) {
            for (int value : part) leaves.push_back(value);
        }
        return leaves;
    }

public:
    int sumLeafNodes(Node* root) {
        if (!root) return 0;
        int total = 0;
        for (int value : gather(root)) total += value;
        return total;
    }
};
