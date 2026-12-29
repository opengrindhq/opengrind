using namespace std;

class Solution {
public:
    ListNode* moveKthFromEnd(ListNode* head, int k) {
        ListNode* trail = head;
        ListNode* prev = nullptr;  // the node before trail: the first node has none
        ListNode* lead = head;
        for (int gap = 1; gap <= k; gap++) lead = lead->next;  // gap is how many links lead is ahead of trail
        while (lead != nullptr) {  // all three move, so the gap stays the same
            prev = trail;
            trail = trail->next;
            lead = lead->next;
        }
        if (prev == nullptr) return head;  // trail never moved: the k-th node from the end is already first
        prev->next = trail->next;
        trail->next = head;
        head = trail;
        return head;
    }
};
