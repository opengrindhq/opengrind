class Solution {
    public ListNode removeOccurrences(ListNode head, int[] pattern) {
        List<Integer> letters = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) {
            letters.add(node.val);
        }
        int k = pattern.length;
        List<Integer> kept = new ArrayList<>();
        for (int i = letters.size() - 1; i >= 0; i--) {
            kept.add(letters.get(i));
            int n = kept.size();
            if (n >= k) {
                boolean match = true;
                for (int j = 0; j < k && match; j++) {
                    if (kept.get(n - 1 - j) != pattern[j]) {
                        match = false;
                    }
                }
                if (match) {
                    kept.subList(n - k, n).clear();
                }
            }
        }
        ListNode result = null;
        for (int c : kept) {
            result = new ListNode(c, result);
        }
        return result;
    }
}
