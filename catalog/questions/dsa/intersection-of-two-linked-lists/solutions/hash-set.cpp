#include <unordered_set>
using namespace std;

class Solution {
public:
    ListNode* getIntersectionNode(ListNode* headA, ListNode* headB) {
        unordered_set<ListNode*> seen;
        ListNode* node = headA;
        while (node != nullptr) {
            seen.insert(node);
            node = node->next;
        }
        node = headB;
        while (node != nullptr) {
            if (seen.count(node)) return node;
            node = node->next;
        }
        return nullptr;
    }
};
