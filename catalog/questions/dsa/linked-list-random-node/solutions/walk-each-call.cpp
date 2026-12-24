#include <random>
using namespace std;

class Solution {
    ListNode* head;
    mt19937 rng{random_device{}()};

public:
    Solution(ListNode* head) : head(head) {}

    int getRandom() {
        int count = 0;
        for (ListNode* node = head; node != nullptr; node = node->next) count++;
        // Every position from 0 to count - 1 is equally likely.
        int steps = uniform_int_distribution<int>(0, count - 1)(rng);
        ListNode* node = head;
        for (int step = 1; step <= steps; step++) node = node->next;
        return node->val;
    }
};
