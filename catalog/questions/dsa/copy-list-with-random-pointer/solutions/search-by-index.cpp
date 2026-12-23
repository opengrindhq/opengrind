#include <vector>
using namespace std;

class Solution {
public:
    Node* copyRandomList(Node* head) {
        vector<Node*> nodes, copies;
        for (Node* node = head; node; node = node->next) {
            nodes.push_back(node);
            copies.push_back(new Node(node->val));
        }
        for (int i = 0; i < (int)nodes.size(); i++) {
            Node* node = nodes[i];
            Node* copy = copies[i];
            if (i + 1 < (int)nodes.size()) copy->next = copies[i + 1];
            if (node->random) {
                int j = 0;
                while (nodes[j] != node->random) j++;  // compare nodes, not values
                copy->random = copies[j];
            }
        }
        return copies.empty() ? nullptr : copies[0];
    }
};
