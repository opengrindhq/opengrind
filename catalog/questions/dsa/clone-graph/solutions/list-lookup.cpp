#include <vector>
using namespace std;

class Solution {
public:
    Node* cloneGraph(Node* node) {
        if (!node) return nullptr;
        vector<Node*> originals, copies;
        vector<Node*> stack = {node};
        while (!stack.empty()) {
            Node* current = stack.back();
            stack.pop_back();
            if (indexOf(originals, current) >= 0) continue;
            originals.push_back(current);
            copies.push_back(new Node(current->val));
            for (Node* x : current->neighbors) stack.push_back(x);
        }

        for (size_t i = 0; i < originals.size(); i++) {
            for (Node* x : originals[i]->neighbors) {
                copies[i]->neighbors.push_back(copies[indexOf(originals, x)]);
            }
        }
        return copies[0];
    }

private:
    int indexOf(const vector<Node*>& originals, Node* target) {
        for (size_t i = 0; i < originals.size(); i++) {
            if (originals[i] == target) return (int)i;
        }
        return -1;
    }
};
