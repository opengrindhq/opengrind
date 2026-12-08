#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    ListNode* modifiedList(vector<int>& nums, ListNode* head) {
        unordered_set<int> banned(nums.begin(), nums.end());
        // The dummy node sits in front of the head, so removing the head needs no special case.
        ListNode* dummy = new ListNode(0, head);
        ListNode* tail = dummy;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            if (banned.count(node->val)) {
                tail->next = node->next;
            } else {
                tail = node;
            }
        }
        return dummy->next;
    }
};
