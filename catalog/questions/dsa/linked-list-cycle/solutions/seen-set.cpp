#include <unordered_set>
using namespace std;

class Solution {
public:
    bool hasCycle(ListNode* head) {
        unordered_set<ListNode*> seen;
        ListNode* node = head;
        while (node != nullptr) {
            if (seen.count(node)) return true;
            seen.insert(node);
            node = node->next;
        }
        return false;
    }
};
