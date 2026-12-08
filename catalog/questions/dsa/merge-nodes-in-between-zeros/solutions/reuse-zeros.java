class Solution {
    public ListNode mergeNodes(ListNode head) {
        ListNode opener = head;  // the zero that starts the group being summed
        int total = 0;
        ListNode cur = head.next;
        while (cur != null) {
            if (cur.val == 0) {
                opener.val = total;  // this node now holds the group's sum
                total = 0;
                if (cur.next == null) {  // the final zero is dropped
                    opener.next = null;
                    break;
                }
                opener.next = cur;
                opener = cur;
            } else {
                total += cur.val;
            }
            cur = cur.next;
        }
        return head;
    }
}
