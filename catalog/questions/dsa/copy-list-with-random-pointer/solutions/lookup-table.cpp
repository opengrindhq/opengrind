#include <unordered_map>
using namespace std;

class Solution {
public:
    Node* copyRandomList(Node* head) {
        unordered_map<Node*, Node*> copies;
        copies[nullptr] = nullptr;
        for (Node* n = head; n; n = n->next) {
            copies[n] = new Node(n->val);
        }
        for (Node* n = head; n; n = n->next) {
            Node* copy = copies[n];
            copy->next = copies[n->next];
            copy->random = copies[n->random];
        }
        return copies[head];
    }
};
