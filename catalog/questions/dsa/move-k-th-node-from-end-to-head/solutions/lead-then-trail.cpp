using namespace std;

class Solution {
public:
    ListNode* moveKthFromEnd(ListNode* head, int k) {
        ListNode* lead = head;
        for (int i = 0; i < k; i++) lead = lead->next;
        ListNode* prev = nullptr;
        ListNode* trail = head;
        while (lead != nullptr) {
            lead = lead->next;
            prev = trail;
            trail = trail->next;
        }
        if (prev == nullptr) return head;
        prev->next = trail->next;
        trail->next = head;
        return trail;
    }
};
