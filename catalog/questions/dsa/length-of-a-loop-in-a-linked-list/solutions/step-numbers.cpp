class Solution {
public:
    int loopLength(ListNode* head) {
        unordered_map<ListNode*, int> firstStep;
        ListNode* node = head;
        int step = 0;
        while (node != nullptr) {
            if (firstStep.count(node)) {
                int first = firstStep[node];
                int length = step - first;
                return length;
            }
            firstStep[node] = step;
            node = node->next;
            step++;
        }
        return 0;
    }
};
