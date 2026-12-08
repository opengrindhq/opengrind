class Solution {
public:
    Node* copyRandomList(Node* head) {
        unordered_map<Node*, Node*> copies;
        copies[nullptr] = nullptr;
        for (Node* n = head; n; n = n->next) copies[n] = new Node(n->val);
        for (Node* n = head; n; n = n->next) {
            copies[n]->next = copies[n->next];
            copies[n]->random = copies[n->random];
        }
        return copies[head];
    }
};
