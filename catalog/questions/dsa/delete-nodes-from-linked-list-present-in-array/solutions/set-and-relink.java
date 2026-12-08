class Solution {
    public ListNode modifiedList(int[] nums, ListNode head) {
        Set<Integer> banned = new HashSet<>();
        for (int x : nums) banned.add(x);
        // The dummy node sits in front of the head, so removing the head needs no special case.
        ListNode dummy = new ListNode(0, head);
        ListNode tail = dummy;
        for (ListNode node = head; node != null; node = node.next) {
            if (banned.contains(node.val)) {
                tail.next = node.next;
            } else {
                tail = node;
            }
        }
        return dummy.next;
    }
}
