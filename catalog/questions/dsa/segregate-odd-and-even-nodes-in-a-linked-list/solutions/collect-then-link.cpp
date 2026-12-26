#include <vector>
using namespace std;

class Solution {
public:
    ListNode* segregateOddEvenNodes(ListNode* head) {
        vector<ListNode*> oddNodes, evenNodes;
        ListNode* node = head;
        while (node != nullptr) {
            // Not "== 1": a negative odd value has a remainder of -1 here.
            if (node->val % 2 != 0) {
                oddNodes.push_back(node);
            } else {
                evenNodes.push_back(node);
            }
            node = node->next;
        }

        vector<ListNode*> nodes = oddNodes;
        nodes.insert(nodes.end(), evenNodes.begin(), evenNodes.end());
        if (nodes.empty()) {
            return nullptr;
        }
        for (int i = 0; i + 1 < (int)nodes.size(); i++) {
            nodes[i]->next = nodes[i + 1];
        }
        nodes.back()->next = nullptr;
        return nodes[0];
    }
};
