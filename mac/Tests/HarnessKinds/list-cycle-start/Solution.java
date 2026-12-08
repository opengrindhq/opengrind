class Solution {
    public ListNode cycleStart(ListNode head) {
        Set<ListNode> seen = new HashSet<>();
        ListNode n = head;
        while (n != null && !seen.contains(n)) {
            seen.add(n);
            n = n.next;
        }
        return n;
    }
}
