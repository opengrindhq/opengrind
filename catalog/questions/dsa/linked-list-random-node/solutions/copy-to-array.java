class Solution {
    private final List<Integer> values = new ArrayList<>();
    private final Random rng = new Random();

    public Solution(ListNode head) {
        for (ListNode node = head; node != null; node = node.next) {
            values.add(node.val);
        }
    }

    public int getRandom() {
        int index = rng.nextInt(values.size());
        return values.get(index);
    }
}
