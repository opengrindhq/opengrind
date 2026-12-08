#include <vector>
using namespace std;

class Solution {
public:
    ListNode* mergeNodes(ListNode* head) {
        ListNode* opener = head;  // the zero that starts the group being summed
        int total = 0;
        ListNode* cur = head->next;
        while (cur != nullptr) {
            if (cur->val == 0) {
                opener->val = total;  // this node now holds the group's sum
                total = 0;
                if (cur->next == nullptr) {  // the final zero is dropped
                    opener->next = nullptr;
                    break;
                }
                opener->next = cur;
                opener = cur;
            } else {
                total += cur->val;
            }
            cur = cur->next;
        }
        return head;
    }
};
