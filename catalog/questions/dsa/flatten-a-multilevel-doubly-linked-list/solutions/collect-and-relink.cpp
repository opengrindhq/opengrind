class Solution {
public:
    Node* flatten(Node* head) {
        // Visit every node in the new order: a node, then its child list in full, then the node after it.
        vector<Node*> order, stack = {head};
        int placed = 0;
        while (!stack.empty()) {
            Node* node = stack.back();
            stack.pop_back();
            if (!node) continue;
            order.push_back(node);
            stack.push_back(node->next);
            stack.push_back(node->child);  // on top, so it is taken first
            placed++;
        }
        for (int i = 0; i < placed; i++) {
            Node* node = order[i];
            node->child = nullptr;
            node->prev = i > 0 ? order[i - 1] : nullptr;
            node->next = i + 1 < placed ? order[i + 1] : nullptr;
        }
        return placed ? order[0] : nullptr;
    }
};
