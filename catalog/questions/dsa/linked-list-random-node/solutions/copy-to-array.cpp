#include <random>
#include <vector>
using namespace std;

class Solution {
    vector<int> values;
    mt19937 rng{random_device{}()};

public:
    Solution(ListNode* head) {
        for (ListNode* node = head; node != nullptr; node = node->next) {
            values.push_back(node->val);
        }
    }

    int getRandom() {
        uniform_int_distribution<int> pick(0, (int)values.size() - 1);
        return values[pick(rng)];
    }
};
