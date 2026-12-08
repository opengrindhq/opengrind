using namespace std;

class Solution {
public:
    ListNode* reverseAlternateK(ListNode* head, int k) {
        ListNode* dummy = new ListNode(0, head);
        ListNode* tail = dummy;
        ListNode* node = head;
        while (node) {
            ListNode* blockFirst = node;
            ListNode* prev = nullptr;
            int count = 0;
            while (node && count < k) {
                ListNode* nxt = node->next;
                node->next = prev;
                prev = node;
                node = nxt;
                count++;
            }
            tail->next = prev;
            blockFirst->next = node;
            tail = blockFirst;
            count = 0;
            while (node && count < k) {
                tail = node;
                node = node->next;
                count++;
            }
        }
        return dummy->next;
    }
};
