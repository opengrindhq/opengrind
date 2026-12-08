class Solution {
    public ListNode removeDuplicates(ListNode head) {
        Set<Integer> seen = new HashSet<>();
        ListNode prev = null;
        ListNode cur = head;
        while (cur != null) {
            if (seen.contains(cur.val)) {
                prev.next = cur.next;
            } else {
                seen.add(cur.val);
                prev = cur;
            }
            cur = cur.next;
        }
        return head;
    }
}
