class Solution {
public:
    void reorderList(ListNode* head) {
        ListNode* node = head;
        while (node && node->next) {
            ListNode* prev = node;
            while (prev->next->next) {
                prev = prev->next;
            }
            ListNode* last = prev->next;
            prev->next = nullptr;
            last->next = node->next;
            node->next = last;
            node = last->next;
        }
    }
};
