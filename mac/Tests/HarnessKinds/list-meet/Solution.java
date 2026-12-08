class Solution {
    public ListNode meet(ListNode a, ListNode b) {
        Set<ListNode> seen = new HashSet<>();
        for (ListNode n = a; n != null; n = n.next) seen.add(n);
        ListNode n = b;
        while (n != null && !seen.contains(n)) n = n.next;
        return n;
    }
}
