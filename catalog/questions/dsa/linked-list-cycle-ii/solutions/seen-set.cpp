#include <unordered_set>
using namespace std;

class Solution {
public:
    ListNode* detectCycle(ListNode* head) {
        unordered_set<ListNode*> seen;
        ListNode* node = head;
        while (node != nullptr) {
            if (seen.count(node)) return node;
            seen.insert(node);
            node = node->next;
        }
        return nullptr;
    }
};
