class Solution {
    public TreeNode sortedListToBst(ListNode head) {
        return build(head, null);
    }

    // Build from the list nodes from start up to, but not including, stop.
    private TreeNode build(ListNode start, ListNode stop) {
        if (start == stop) {
            return null;
        }
        ListNode slow = start;
        ListNode fast = start;
        while (fast != stop && fast.next != stop) {
            slow = slow.next;
            fast = fast.next.next;
        }
        ListNode middle = slow;
        TreeNode left = build(start, middle);
        TreeNode right = build(middle.next, stop);
        return new TreeNode(middle.val, left, right);
    }
}
