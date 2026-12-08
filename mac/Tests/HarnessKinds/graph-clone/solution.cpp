class Solution {
public:
    Node* cloneGraph(Node* node) {
        if (!node) return nullptr;
        unordered_map<Node*, Node*> copies;
        return copy(node, copies);
    }

private:
    Node* copy(Node* n, unordered_map<Node*, Node*>& copies) {
        if (copies.count(n)) return copies[n];
        Node* c = copies[n] = new Node(n->val);
        for (Node* x : n->neighbors) c->neighbors.push_back(copy(x, copies));
        return c;
    }
};
