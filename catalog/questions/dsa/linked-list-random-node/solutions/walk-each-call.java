class Solution {
    private final ListNode head;
    private final Random rng = new Random();

    public Solution(ListNode head) {
        this.head = head;
    }

    public int getRandom() {
        int count = 0;
        for (ListNode node = head; node != null; node = node.next) count++;
        // Every position from 0 to count - 1 is equally likely.
        int steps = rng.nextInt(count);
        ListNode node = head;
        for (int step = 1; step <= steps; step++) node = node.next;
        return node.val;
    }
}
