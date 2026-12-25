#include <vector>
using namespace std;

class Solution {
public:
    int getDecimalValue(ListNode* head) {
        int value = 0;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            int bit = node->val;
            int doubled = value * 2;  // every bit read so far moves one place left
            value = doubled + bit;
        }
        return value;
    }
};
