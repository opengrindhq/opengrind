class Solution {
public:
    ListNode* removeNodes(ListNode* head) {
        // Reverse the list, so the walk starts at the end.
        ListNode* prev = nullptr;
        while (head != nullptr) {
            ListNode* next = head->next;
            head->next = prev;
            prev = head;
            head = next;
        }
        // Walk from the end, keeping each node that is at least the largest value seen so far.
        ListNode* kept = nullptr;
        int best = 0;
        while (prev != nullptr) {
            ListNode* next = prev->next;
            if (prev->val >= best) {
                best = prev->val;
                prev->next = kept;
                kept = prev;
            }
            prev = next;
        }
        return kept;
    }
};
