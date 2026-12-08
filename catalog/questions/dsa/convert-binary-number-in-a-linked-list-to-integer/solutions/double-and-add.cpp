#include <vector>
using namespace std;

class Solution {
public:
    int getDecimalValue(ListNode* head) {
        int value = 0;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            value = value * 2 + node->val;
        }
        return value;
    }
};
