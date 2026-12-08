#include <vector>
using namespace std;

class Solution {
public:
    ListNode* foldAndMerge(ListNode* head) {
        int count = 0;
        for (ListNode* node = head; node; node = node->next) count++;
        int half = count / 2;
        ListNode* prev = nullptr;
        ListNode* cur = head;
        for (int i = 0; i < half; i++) {
            ListNode* nxt = cur->next;
            cur->next = prev;
            prev = cur;
            cur = nxt;
        }
        ListNode* dummy = new ListNode(0, nullptr);
        ListNode* tail = dummy;
        ListNode* first = prev;
        ListNode* second = cur;
        while (first && second) {
            tail->next = new ListNode(first->val * second->val, nullptr);
            tail = tail->next;
            first = first->next;
            second = second->next;
        }
        return dummy->next;
    }
};
