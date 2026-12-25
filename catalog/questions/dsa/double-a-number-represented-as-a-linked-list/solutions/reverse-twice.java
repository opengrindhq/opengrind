class Solution {
    public ListNode doubleIt(ListNode head) {
        head = reverse(head);
        int carry = 0;
        ListNode last = null;
        for (ListNode node = head; node != null; node = node.next) {
            int digit = node.val;
            int total = 2 * digit + carry;
            node.val = total % 10;
            carry = total / 10;
            last = node;
        }
        if (carry > 0) {
            ListNode extra = new ListNode(carry);
            last.next = extra;
        }
        return reverse(head);
    }

    private ListNode reverse(ListNode node) {
        ListNode prev = null;
        while (node != null) {
            ListNode next = node.next;
            node.next = prev;
            prev = node;
            node = next;
        }
        return prev;
    }
}
