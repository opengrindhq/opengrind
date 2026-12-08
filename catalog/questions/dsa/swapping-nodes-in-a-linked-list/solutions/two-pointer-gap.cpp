#include <utility>
using namespace std;

class Solution {
public:
    ListNode* swapNodes(ListNode* head, int k) {
        ListNode* first = head;
        for (int i = 1; i < k; i++) {
            first = first->next;
        }
        // The second node starts at the head. The scout runs ahead to the last node, and second moves with it.
        ListNode* second = head;
        ListNode* scout = first;
        while (scout->next != nullptr) {
            scout = scout->next;
            second = second->next;
        }
        swap(first->val, second->val);
        return head;
    }
};
