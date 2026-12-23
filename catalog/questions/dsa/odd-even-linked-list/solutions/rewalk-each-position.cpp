#include <vector>
using namespace std;

class Solution {
public:
    ListNode* oddEvenList(ListNode* head) {
        int count = 0;
        for (ListNode* node = head; node; node = node->next) count++;
        vector<int> order;
        for (int index = 0; index < count; index += 2) order.push_back(index);
        for (int index = 1; index < count; index += 2) order.push_back(index);
        vector<ListNode*> nodes;
        for (int index : order) {
            ListNode* node = head;
            for (int step = 0; step < index; step++) node = node->next;
            nodes.push_back(node);
        }
        for (int i = 0; i + 1 < (int)nodes.size(); i++) nodes[i]->next = nodes[i + 1];
        if (nodes.empty()) return nullptr;
        nodes.back()->next = nullptr;
        return nodes[0];
    }
};
