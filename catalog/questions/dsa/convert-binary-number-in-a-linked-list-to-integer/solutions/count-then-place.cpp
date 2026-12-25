#include <vector>
using namespace std;

class Solution {
public:
    int getDecimalValue(ListNode* head) {
        int length = 0;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            length += 1;
        }
        int value = 0;
        int after = length;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            after -= 1;  // how many nodes come after this one
            int place = 1 << after;
            int bit = node->val;
            int adds = bit * place;
            value += adds;
        }
        return value;
    }
};
