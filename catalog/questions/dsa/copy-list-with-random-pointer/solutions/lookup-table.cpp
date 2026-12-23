#include <unordered_map>
using namespace std;

class Solution {
public:
    Node* copyRandomList(Node* head) {
        unordered_map<Node*, Node*> copies;  // each original node -> its copy
        for (Node* node = head; node; node = node->next) {
            Node* copy = new Node(node->val);
            copies[node] = copy;
        }
        copies[nullptr] = nullptr;  // an empty link is copied as an empty link
        for (Node* node = head; node; node = node->next) {
            Node* copy = copies[node];
            copy->next = copies[node->next];
            copy->random = copies[node->random];
        }
        return copies[head];
    }
};
