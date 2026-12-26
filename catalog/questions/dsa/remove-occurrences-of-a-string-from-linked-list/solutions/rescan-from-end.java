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
        while (true) {
            int found = -1;
            for (int i = letters.size() - k; i >= 0; i--) {
                if (letters.subList(i, i + k).equals(target)) {
                    found = i;
                    break;
                }
            }
            if (found < 0) break;
            letters.subList(found, found + k).clear();
        }
        ListNode result = null;
        for (int i = letters.size() - 1; i >= 0; i--) {
            result = new ListNode(letters.get(i), result);
        }
        return result;
    }
}
