class Solution {
public:
    Node* flatten(Node* head) {
        walk(head);
        return head;
    }

private:
    // Flattens the list that starts at node, and returns the last node of the result.
    Node* walk(Node* node) {
        Node* last = nullptr;
        while (node) {
            Node* rest = node->next;  // save it: the splice overwrites this link
            if (node->child) {
                Node* first = node->child;
                Node* tail = walk(first);  // the child list is flat now, and ends at tail
                node->next = first;
                first->prev = node;
                node->child = nullptr;
                tail->next = rest;
                if (rest) rest->prev = tail;
                last = tail;
            } else {
                last = node;
            }
            node = rest;
        }
        return last;
    }
};
