#include <vector>
using namespace std;

class Solution {
public:
    vector<int> postorder(Node* root) {
        if (!root) return {};
        vector<int> out;
        vector<Node*> stack{root};
        while (!stack.empty()) {
            Node* node = stack.back();
            stack.pop_back();
            out.push_back(node->val);
            for (Node* child : node->children) stack.push_back(child);  // the last child is on top, so it is taken next
        }
        vector<int> result(out.rbegin(), out.rend());
        return result;
    }
};
