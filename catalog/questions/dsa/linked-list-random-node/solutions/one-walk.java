class Solution {
    private final ListNode head;
    private final Random rng = new Random();

    public Solution(ListNode head) {
        this.head = head;
    }

    public int getRandom() {
        ListNode answer = null;
        int seen = 0;
        for (ListNode node = head; node != null; node = node.next) {
            seen++;
            // The newest node takes the answer with chance one over the number of nodes seen so far.
            int draw = 1 + rng.nextInt(seen);
            if (draw == 1) answer = node;
        }
        return answer.val;
    }
}
