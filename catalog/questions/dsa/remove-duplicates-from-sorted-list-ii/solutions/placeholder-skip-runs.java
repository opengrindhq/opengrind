class Solution {
    public ListNode deleteDuplicates(ListNode head) {
        ListNode dummy = new ListNode(0, head);
        ListNode prev = dummy;
        ListNode node = head;
        while (node != null) {
            if (node.next != null && node.next.val == node.val) {
                // Step past the whole run of equal values, so none of its copies is kept.
                int value = node.val;
                while (node != null && node.val == value) {
                    node = node.next;
                }
                prev.next = node;
            } else {
                prev = node;
                node = node.next;
            }
        }
        return dummy.next;
    }
}
