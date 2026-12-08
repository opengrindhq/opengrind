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
            pair<Node*, int> top = stack.back();
            stack.pop_back();
            best = max(best, top.second);
            for (Node* child : top.first->children) stack.push_back(make_pair(child, top.second + 1));
        }
        return best;
    }
};
