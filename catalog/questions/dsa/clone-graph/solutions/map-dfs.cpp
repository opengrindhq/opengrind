#include <unordered_map>
using namespace std;

class Solution {
public:
    Node* cloneGraph(Node* node) {
        if (!node) return nullptr;
        unordered_map<Node*, Node*> copies;
        return cloneFrom(node, copies);
    }

private:
    Node* cloneFrom(Node* current, unordered_map<Node*, Node*>& copies) {
        if (copies.count(current)) return copies[current];
        Node* clone = new Node(current->val);
        copies[current] = clone;
        for (Node* x : current->neighbors) {
            clone->neighbors.push_back(cloneFrom(x, copies));
        }
        return clone;
    }
};
