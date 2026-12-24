#include <random>
using namespace std;

class Solution {
    ListNode* head;
    mt19937 rng{random_device{}()};

public:
    Solution(ListNode* head) : head(head) {}

    int getRandom() {
        ListNode* answer = nullptr;
        int seen = 0;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            seen++;
            // The newest node takes the answer with chance one over the number of nodes seen so far.
            int draw = uniform_int_distribution<int>(1, seen)(rng);
            if (draw == 1) answer = node;
        }
        return answer->val;
    }
};
