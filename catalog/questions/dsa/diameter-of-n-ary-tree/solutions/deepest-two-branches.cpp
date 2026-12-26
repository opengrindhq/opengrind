#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int diameter(Node* root) {
        vector<Node*> order;
        vector<Node*> stack{root};
        while (!stack.empty()) {
            Node* node = stack.back();
            stack.pop_back();
            order.push_back(node);
            for (Node* child : node->children) stack.push_back(child);
        }
        unordered_map<Node*, int> height;
        int best = 0;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            Node* node = order[i];
            int first = 0, second = 0;
            for (Node* child : node->children) {
                int branch = height[child] + 1;
                if (branch > first) {
                    second = first;
                    first = branch;
                } else if (branch > second) {
                    second = branch;
                }
            }
            height[node] = first;
            // bend: the longest path whose highest node is this one.
            int bend = first + second;
            best = max(best, bend);
        }
        return best;
    }
};
