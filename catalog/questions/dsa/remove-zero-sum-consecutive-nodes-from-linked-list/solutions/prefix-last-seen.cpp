#include <unordered_map>
using namespace std;

class Solution {
public:
    ListNode* removeZeroSumSublists(ListNode* head) {
        ListNode* dummy = new ListNode(0, head);
        unordered_map<long long, ListNode*> last;
        long long total = 0;
        for (ListNode* node = dummy; node != nullptr; node = node->next) {
            total += node->val;
            last[total] = node;
        }
        total = 0;
        for (ListNode* node = dummy; node != nullptr; node = node->next) {
            total += node->val;
            // Everything between this node and the last node with the same running sum adds up to zero.
            node->next = last[total]->next;
        }
        return dummy->next;
    }
};
