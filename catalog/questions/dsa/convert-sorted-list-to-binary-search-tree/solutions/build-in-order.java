class Solution {
    private ListNode cursor;

    public TreeNode sortedListToBst(ListNode head) {
        int size = 0;
        for (ListNode node = head; node != null; node = node.next) {
            size++;
        }
        cursor = head;
        return build(size);
    }

    private TreeNode build(int count) {
        if (count == 0) {
            return null;
        }
        int leftCount = count / 2;
        int rightCount = count - leftCount - 1;
        TreeNode left = build(leftCount);
        int value = cursor.val;
        cursor = cursor.next;
        TreeNode right = build(rightCount);
        return new TreeNode(value, left, right);
    }
}
