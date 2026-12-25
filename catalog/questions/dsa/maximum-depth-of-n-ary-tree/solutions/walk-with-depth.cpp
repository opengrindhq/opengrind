#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDepth(Node* root) {
        if (!root) return 0;
        int best = 0;
        vector<pair<Node*, int>> stack{make_pair(root, 1)};
        while (!stack.empty()) {
            Node* node = stack.back().first;
            int depth = stack.back().second;
            stack.pop_back();
            best = max(best, depth);
            for (Node* child : node->children) stack.push_back(make_pair(child, depth + 1));
        }
        return best;
    }
};
