#include <vector>
using namespace std;

class Solution {
public:
    ListNode* addHalves(ListNode* head) {
        vector<int> digits;
        for (ListNode* node = head; node != nullptr; node = node->next) digits.push_back(node->val);
        int n = digits.size();
        int first = (n + 1) / 2;
        int i = first - 1, j = n - 1, carry = 0;
        vector<int> out;
        while (i >= 0 || j >= first || carry > 0) {
            int total = carry;
            if (i >= 0) total += digits[i--];
            if (j >= first) total += digits[j--];
            out.push_back(total % 10);
            carry = total / 10;
        }
        while (out.size() > 1 && out.back() == 0) out.pop_back();
        if (out.empty()) out.push_back(0);
        ListNode* result = nullptr;
        for (int d : out) result = new ListNode(d, result);
        return result;
    }
};
