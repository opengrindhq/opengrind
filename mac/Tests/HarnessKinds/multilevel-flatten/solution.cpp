class Solution {
public:
    Node* flatten(Node* head) {
        walk(head);
        return head;
    }

private:
    Node* walk(Node* node) {
        Node* last = nullptr;
        while (node) {
            Node* nxt = node->next;
            if (node->child) {
                Node* childLast = walk(node->child);
                node->next = node->child;
                node->child->prev = node;
                node->child = nullptr;
                childLast->next = nxt;
                if (nxt) nxt->prev = childLast;
                last = childLast;
            } else {
                last = node;
            }
            node = nxt;
        }
        return last;
    }
};
