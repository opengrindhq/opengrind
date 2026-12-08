class Solution {
    public boolean isKBalanced(ListNode head, int k) {
        long total = 0;
        for (ListNode node = head; node != null; node = node.next) total += node.val;
        long prefix = 0;
        for (ListNode node = head; node != null; node = node.next) {
            long diff = 2 * prefix + node.val - total;
            if (Math.abs(diff) > k) return false;
            prefix += node.val;
        }
        return true;
    }
}
