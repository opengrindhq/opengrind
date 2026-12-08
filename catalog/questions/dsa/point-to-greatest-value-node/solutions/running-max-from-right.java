class Solution {
    public int[] greatestToRight(ListNode head) {
        List<Integer> values = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) values.add(node.val);
        int n = values.size();
        int[] result = new int[n];
        int running = -1;
        for (int i = n - 1; i >= 0; i--) {
            result[i] = running;
            running = Math.max(running, values.get(i));
        }
        return result;
    }
}
