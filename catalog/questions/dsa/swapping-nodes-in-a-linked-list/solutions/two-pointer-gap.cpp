#include <utility>
using namespace std;

class Solution {
public:
    ListNode* swapNodes(ListNode* head, int k) {
        int gap = k - 1; // the k-th node from the end is this many links before the last node
        ListNode* first = head;
        for (int taken = 1; taken <= gap; taken++) {
            first = first->next;
        }
        // scout starts gap links ahead of second. They move together, so the gap never changes.
        ListNode* scout = first;
        ListNode* second = head;
        while (scout->next != nullptr) {
            scout = scout->next;
            second = second->next;
        }
        swap(first->val, second->val);
        return head;
    }
};
