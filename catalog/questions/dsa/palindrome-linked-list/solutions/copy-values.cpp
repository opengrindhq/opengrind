class Solution {
public:
    bool isPalindrome(ListNode* head) {
        vector<int> values;
        ListNode* node = head;
        while (node != nullptr) {
            values.push_back(node->val);
            node = node->next;
        }
        int left = 0, right = (int)values.size() - 1;
        while (left < right) {
            int front = values[left], back = values[right];
            if (front != back) return false;
            left++;
            right--;
        }
        return true;
    }
};
