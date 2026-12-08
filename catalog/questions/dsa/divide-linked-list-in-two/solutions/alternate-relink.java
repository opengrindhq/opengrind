class Solution {
    public List<ListNode> splitAlternating(ListNode head) {
        ListNode oddHead = head;
        ListNode evenHead = head == null ? null : head.next;
        ListNode odd = oddHead, even = evenHead;
        while (even != null && even.next != null) {
            odd.next = even.next;
            odd = odd.next;
            even.next = odd.next;
            even = even.next;
        }
        if (odd != null) odd.next = null;
        return new ArrayList<>(Arrays.asList(oddHead, evenHead));
    }
}
