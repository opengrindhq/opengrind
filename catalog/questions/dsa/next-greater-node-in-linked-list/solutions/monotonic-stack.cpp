#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nextLargerNodes(ListNode* head) {
        vector<int> values;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            values.push_back(node->val);
        }
        vector<int> answer(values.size(), 0);
        // Positions still waiting for a larger value. Their values get smaller from the bottom up.
        vector<int> waiting;
        for (int i = 0; i < (int)values.size(); i++) {
            while (!waiting.empty() && values[waiting.back()] < values[i]) {
                answer[waiting.back()] = values[i];
                waiting.pop_back();
            }
            waiting.push_back(i);
        }
        return answer;
    }
};
