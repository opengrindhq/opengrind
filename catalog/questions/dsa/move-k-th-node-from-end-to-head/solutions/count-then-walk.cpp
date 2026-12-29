using namespace std;

class Solution {
public:
    ListNode* moveKthFromEnd(ListNode* head, int k) {
        ListNode* node = head;
        int length = 0;
        while (node != nullptr) {
            length++;
            node = node->next;
        }
        int front = length - k;  // how many nodes stand in front of the one to move
        if (front == 0) return head;  // it is already first
        ListNode* prev = head;
        int place = 1;  // prev is this many nodes from the start
        while (place < front) {
            prev = prev->next;
            place++;
        }
        ListNode* target = prev->next;
        prev->next = target->next;
        target->next = head;
        head = target;
        return head;
    }
};
