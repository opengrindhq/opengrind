class Solution {
    public int[] nextLargerNodes(ListNode head) {
        List<Integer> values = readValues(head);
        int n = values.size();
        int[] answer = new int[n];
        // Positions still waiting for a larger value. Their values never rise from bottom to top.
        Deque<Integer> waiting = new ArrayDeque<>();
        for (int i = 0; i < n; i++) {
            int v = values.get(i);
            while (!waiting.isEmpty() && values.get(waiting.peek()) < v) {
                int j = waiting.pop();
                answer[j] = v;
            }
            waiting.push(i);
        }
        return answer;
    }

    private List<Integer> readValues(ListNode head) {
        List<Integer> values = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) {
            values.add(node.val);
        }
        return values;
    }
}
