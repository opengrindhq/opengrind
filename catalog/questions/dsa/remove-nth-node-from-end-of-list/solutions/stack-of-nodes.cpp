#include <vector>
using namespace std;

class Solution {
public:
    ListNode* removeNthFromEnd(ListNode* head, int n) {
        ListNode* dummy = new ListNode(0, head); // stands in front, so the first node has a node before it too
        vector<ListNode*> nodes;
        ListNode* cur = dummy;
        while (cur != nullptr) {
            nodes.push_back(cur);
            cur = cur->next;
        }
        int back = n + 1; // the node before the target is one place further back than the target
        ListNode* before = nodes[nodes.size() - back];
        before->next = before->next->next;
        return dummy->next;
    }
};
