#include <unordered_set>
using namespace std;

class Solution {
public:
    ListNode* removeDuplicates(ListNode* head) {
        unordered_set<int> seen;
        ListNode* prev = nullptr;
        ListNode* cur = head;
        while (cur) {
            if (seen.count(cur->val)) {
                prev->next = cur->next;
            } else {
                seen.insert(cur->val);
                prev = cur;
            }
            cur = cur->next;
        }
        return head;
    }
};
