class Solution {
    public ListNode removeZeroSumSublists(ListNode head) {
        ListNode dummy = new ListNode(0, head);
        Map<Long, ListNode> last = new HashMap<>();
        long total = 0;
        for (ListNode node = dummy; node != null; node = node.next) {
            total += node.val;
            last.put(total, node);
        }
        total = 0;
        for (ListNode node = dummy; node != null; node = node.next) {
            total += node.val;
            // The values after this node, up to lastNode, add up to zero.
            ListNode lastNode = last.get(total);
            node.next = lastNode.next;
        }
        return dummy.next;
    }
}
