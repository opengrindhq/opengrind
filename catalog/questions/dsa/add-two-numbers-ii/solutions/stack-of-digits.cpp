#include <vector>
using namespace std;

class Solution {
public:
    ListNode* addTwoNumbers(ListNode* l1, ListNode* l2) {
        vector<int> stack1, stack2;
        for (ListNode* node = l1; node != nullptr; node = node->next) stack1.push_back(node->val);
        for (ListNode* node = l2; node != nullptr; node = node->next) stack2.push_back(node->val);
        ListNode* head = nullptr;
        int carry = 0;
        while (!stack1.empty() || !stack2.empty() || carry != 0) {
            int total = carry;
            if (!stack1.empty()) {
                total += stack1.back();
                stack1.pop_back();
            }
            if (!stack2.empty()) {
                total += stack2.back();
                stack2.pop_back();
            }
            carry = total / 10;
            int digit = total % 10;
            head = new ListNode(digit, head);
        }
        return head;
    }
};
