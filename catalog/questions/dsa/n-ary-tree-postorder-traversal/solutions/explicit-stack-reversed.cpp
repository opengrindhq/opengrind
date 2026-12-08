#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> postorder(Node* root) {
        vector<int> out;
        if (!root) return out;
        vector<Node*> stack{root};
        while (!stack.empty()) {
            Node* node = stack.back();
            stack.pop_back();
            out.push_back(node->val);
            for (Node* child : node->children) stack.push_back(child);
        }
        reverse(out.begin(), out.end());
        return out;
    }
};
