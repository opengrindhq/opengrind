#include <vector>
using namespace std;

class Solution {
public:
    int sumLeafNodes(Node* root) {
        if (!root) return 0;
        int total = 0;
        vector<Node*> stack{root};
        while (!stack.empty()) {
            Node* node = stack.back();
            stack.pop_back();
            if (node->children.empty()) {
                total += node->val;
            } else {
                for (Node* child : node->children) stack.push_back(child);
            }
        }
        return total;
    }
};
