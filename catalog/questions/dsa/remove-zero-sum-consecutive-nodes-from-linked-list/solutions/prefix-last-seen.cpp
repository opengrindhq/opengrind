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
            // The values after this node, up to lastNode, add up to zero.
            ListNode* lastNode = last[total];
            node->next = lastNode->next;
        }
        return dummy->next;
    }
};
