#include <algorithm>
using namespace std;

class Solution {
public:
    int pairSum(ListNode* head) {
        // A slow pointer stops at the start of the second half when the fast pointer reaches the end.
        ListNode* slow = head;
        ListNode* fast = head;
        while (fast && fast->next) {
            slow = slow->next;
            fast = fast->next->next;
        }
        // Reverse the second half in place.
        ListNode* prev = nullptr;
        while (slow) {
            ListNode* next = slow->next;
            slow->next = prev;
            prev = slow;
            slow = next;
        }
        // Walk the first half and the reversed second half together.
        int best = 0;
        ListNode* first = head;
        ListNode* second = prev;
        while (second) {
            best = max(best, first->val + second->val);
            first = first->next;
            second = second->next;
        }
        return best;
    }
};
