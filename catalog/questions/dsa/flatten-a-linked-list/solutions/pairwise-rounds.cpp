#include <vector>
using namespace std;

class Solution {
public:
    Node* mergeChains(Node* a, Node* b) {
        Node* head = nullptr;
        Node* tail = nullptr;
        while (a && b) {
            Node* pick;
            if (a->val <= b->val) {
                pick = a;
                a = a->child;
            } else {
                pick = b;
                b = b->child;
            }
            if (!tail) head = pick;
            else tail->child = pick;
            tail = pick;
        }
        Node* rest = a ? a : b;
        if (!tail) return rest;
        tail->child = rest;
        return head;
    }

    vector<int> flatten(Node* head) {
        vector<Node*> chains;
        for (Node* node = head; node; node = node->next) chains.push_back(node);
        while (chains.size() > 1) {
            vector<Node*> paired;
            for (size_t i = 0; i < chains.size(); i += 2) {
                if (i + 1 < chains.size()) paired.push_back(mergeChains(chains[i], chains[i + 1]));
                else paired.push_back(chains[i]);
            }
            chains = paired;
        }
        vector<int> values;
        for (Node* node = chains.empty() ? nullptr : chains[0]; node; node = node->child) {
            values.push_back(node->val);
        }
        return values;
    }
};
