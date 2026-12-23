#include <vector>
using namespace std;

class Solution {
public:
    ListNode* oddEvenList(ListNode* head) {
        vector<ListNode*> nodes;
        for (ListNode* node = head; node; node = node->next) nodes.push_back(node);
        vector<ListNode*> order;
        for (int i = 0; i < (int)nodes.size(); i += 2) order.push_back(nodes[i]);
        for (int i = 1; i < (int)nodes.size(); i += 2) order.push_back(nodes[i]);
        for (int i = 0; i + 1 < (int)order.size(); i++) {
            ListNode* a = order[i];
            ListNode* b = order[i + 1];
            a->next = b;
        }
        if (order.empty()) return nullptr;
        order.back()->next = nullptr;
        return order[0];
    }
};
