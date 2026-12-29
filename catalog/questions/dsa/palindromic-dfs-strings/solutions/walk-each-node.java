class Solution {
    public boolean[] findAnswer(int[] parent, String s) {
        int n = parent.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int v = 0; v < n; v++) children.add(new ArrayList<>());
        for (int child = 1; child < n; child++) children.get(parent[child]).add(child);

        boolean[] answer = new boolean[n];
        for (int start = 0; start < n; start++) {
            StringBuilder letters = new StringBuilder();
            // A stack of {node, finished}: a node's letter is added after its children, the children in increasing order.
            Deque<int[]> stack = new ArrayDeque<>();
            stack.push(new int[]{start, 0});
            while (!stack.isEmpty()) {
                int[] entry = stack.pop();
                int node = entry[0];
                boolean finished = entry[1] == 1;
                if (finished) {
                    letters.append(s.charAt(node));
                } else {
                    stack.push(new int[]{node, 1});
                    List<Integer> kids = children.get(node);
                    for (int k = kids.size() - 1; k >= 0; k--) stack.push(new int[]{kids.get(k), 0});
                }
            }
            String text = letters.toString();
            String backwards = letters.reverse().toString();
            answer[start] = text.equals(backwards);
        }
        return answer;
    }
}
