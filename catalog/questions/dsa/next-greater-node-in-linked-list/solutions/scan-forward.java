class Solution {
    public int[] nextLargerNodes(ListNode head) {
        List<Integer> values = readValues(head);
        int n = values.size();
        int[] answer = new int[n];
        for (int i = 0; i < n; i++) {
            int v = values.get(i);
            for (int j = i + 1; j < n; j++) {
                if (values.get(j) > v) {
                    answer[i] = values.get(j);
                    break;
                }
            }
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
