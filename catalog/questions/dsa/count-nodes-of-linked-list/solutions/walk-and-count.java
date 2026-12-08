class Solution {
    public int countNodes(ListNode head) {
        int count = 0;
        for (ListNode node = head; node != null; node = node.next) {
            count++;
        }
        return count;
    }
}
