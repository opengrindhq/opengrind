class Solution {
public:
    ListNode* deleteMaxNode(ListNode* head) {
        ListNode* best = head;
        ListNode* bestPrev = nullptr;
        ListNode* prev = nullptr;
        for (ListNode* cur = head; cur != nullptr; cur = cur->next) {
            if (cur->val > best->val) {
                best = cur;
                bestPrev = prev;
            }
            prev = cur;
        }
        if (bestPrev == nullptr) {
            return head->next;
        }
        bestPrev->next = best->next;
        return head;
    }
};
