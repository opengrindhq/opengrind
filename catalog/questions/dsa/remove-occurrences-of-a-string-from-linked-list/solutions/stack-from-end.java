class Solution {
    public ListNode removeOccurrences(ListNode head, int[] pattern) {
        List<Integer> letters = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) {
            letters.add(node.val);
        }
        List<Integer> target = new ArrayList<>();
        for (int letter : pattern) {
            target.add(letter);
        }
        int k = pattern.length;
        List<Integer> kept = new ArrayList<>();
        for (int i = letters.size() - 1; i >= 0; i--) {
            int letter = letters.get(i);
            kept.add(letter);
            // The newest k letters (or all, if fewer), newest first, so they read in list order.
            int start = Math.max(0, kept.size() - k);
            List<Integer> top = new ArrayList<>(kept.subList(start, kept.size()));
            Collections.reverse(top);
            if (top.equals(target)) {
                kept.subList(start, kept.size()).clear();
            }
        }
        ListNode result = null;
        for (int letter : kept) {
            result = new ListNode(letter, result);
        }
        return result;
    }
}
