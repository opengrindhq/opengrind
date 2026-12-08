#include <vector>
using namespace std;

class Solution {
public:
    ListNode* reverseBlocks(ListNode* head, vector<int>& blocks) {
        ListNode* dummy = new ListNode(0, head);
        ListNode* prev = dummy;
        for (int size : blocks) {
            ListNode* first = prev->next;
            if (!first) break;
            ListNode* end = first;
            int count = 0;
            while (end && count < size) {
                end = end->next;
                count++;
            }
            bool lastBlock = count < size;
            ListNode* cur = first;
            ListNode* revPrev = end;
            for (int i = 0; i < count; i++) {
                ListNode* nxt = cur->next;
                cur->next = revPrev;
                revPrev = cur;
                cur = nxt;
            }
            prev->next = revPrev;
            prev = first;
            if (lastBlock) break;
        }
        return dummy->next;
    }
};
