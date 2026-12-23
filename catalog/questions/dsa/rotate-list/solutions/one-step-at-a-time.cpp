class Solution {
public:
    ListNode* rotateRight(ListNode* head, int k) {
        for (int shift = 0; shift < k; shift++) {
            if (head == nullptr || head->next == nullptr) return head;
            ListNode* prev = nullptr;
            ListNode* tail = head;
            while (tail->next != nullptr) {
                prev = tail;
                tail = tail->next;
            }
            prev->next = nullptr;
            tail->next = head;
            head = tail;
        }
        return head;
    }
};
