#include <vector>
using namespace std;

class Solution {
public:
    vector<ListNode*> splitAlternating(ListNode* head) {
        ListNode* oddHead = head;
        ListNode* evenHead = head ? head->next : nullptr;
        ListNode* odd = oddHead;
        ListNode* even = evenHead;
        while (even && even->next) {
            odd->next = even->next;
            odd = odd->next;
            even->next = odd->next;
            even = even->next;
        }
        if (odd) odd->next = nullptr;
        return {oddHead, evenHead};
    }
};
