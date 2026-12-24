#include <vector>
using namespace std;

class Solution {
public:
    ListNode* addHalves(ListNode* head) {
        vector<int> digits;
        for (ListNode* node = head; node != nullptr; node = node->next) digits.push_back(node->val);
        int n = digits.size();
        int split = (n + 1) / 2;
        int i = split - 1, j = n - 1, carry = 0;
        vector<int> out;
        while (i >= 0 || j >= split || carry > 0) {
            int first = 0, second = 0;
            if (i >= 0) first = digits[i--];
            if (j >= split) second = digits[j--];
            int total = first + second + carry;
            int digit = total % 10;
            out.push_back(digit);
            carry = total / 10;
        }
        while (out.size() > 1 && out.back() == 0) out.pop_back();
        if (out.empty()) out.push_back(0);
        ListNode* result = nullptr;
        for (int digit : out) result = new ListNode(digit, result);
        return result;
    }
};
