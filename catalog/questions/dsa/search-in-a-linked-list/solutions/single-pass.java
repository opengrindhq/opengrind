class Solution {
    public int searchList(ListNode head, int k) {
        for (ListNode node = head; node != null; node = node.next) {
            if (node.val == k) {
                return 1;
            }
        }
        return 0;
    }
}
