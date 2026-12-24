class Solution {
public:
    TreeNode* sortedListToBst(ListNode* head) {
        int size = 0;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            size++;
        }
        cursor = head;
        return build(size);
    }

private:
    ListNode* cursor = nullptr;

    TreeNode* build(int count) {
        if (count == 0) {
            return nullptr;
        }
        int leftCount = count / 2;
        int rightCount = count - leftCount - 1;
        TreeNode* left = build(leftCount);
        int value = cursor->val;
        cursor = cursor->next;
        TreeNode* right = build(rightCount);
        return new TreeNode(value, left, right);
    }
};
