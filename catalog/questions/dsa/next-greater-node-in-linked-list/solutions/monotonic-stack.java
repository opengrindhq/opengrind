class Solution {
    public int[] nextLargerNodes(ListNode head) {
        List<Integer> values = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) {
            values.add(node.val);
        }
        int n = values.size();
        int[] answer = new int[n];
        // Positions still waiting for a larger value. Their values get smaller from the bottom up.
        Deque<Integer> waiting = new ArrayDeque<>();
        for (int i = 0; i < n; i++) {
            int v = values.get(i);
            while (!waiting.isEmpty() && values.get(waiting.peek()) < v) {
                answer[waiting.pop()] = v;
            }
            waiting.push(i);
        }
        return answer;
    }
}
