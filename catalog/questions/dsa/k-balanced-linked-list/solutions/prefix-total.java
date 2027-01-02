class Solution {
    public boolean isKBalanced(ListNode head, int k) {
        long total = 0;
        for (ListNode node = head; node != null; node = node.next) total += node.val;
        long before = 0;
        for (ListNode node = head; node != null; node = node.next) {
            // before, this node's value and after always add up to total.
            long after = total - before - node.val;
            long gap = Math.abs(before - after);
            if (gap > k) return false;
            before += node.val;
        }
        return true;
    }
}
