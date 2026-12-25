#include <vector>
using namespace std;

class Solution {
public:
    ListNode* doubleIt(ListNode* head) {
        vector<int> digits;
        for (ListNode* node = head; node != nullptr; node = node->next) digits.push_back(node->val);
        int carry = 0;
        ListNode* result = nullptr;
        // Walk from the last digit to the first, so each carry lands on the digit before it.
        for (int i = (int)digits.size() - 1; i >= 0; i--) {
            int digit = digits[i];
            int total = 2 * digit + carry;
            carry = total / 10;
            result = new ListNode(total % 10, result);
        }
        if (carry > 0) result = new ListNode(carry, result);
        return result;
    }
};
