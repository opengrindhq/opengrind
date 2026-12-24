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
        int index = uniform_int_distribution<int>(0, (int)values.size() - 1)(rng);
        return values[index];
    }
};
