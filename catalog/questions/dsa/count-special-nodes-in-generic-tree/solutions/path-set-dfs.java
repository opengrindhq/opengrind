class Solution {
    public int countSpecialNodes(int[] encoding) {
        List<Integer> values = new ArrayList<>();
        values.add(encoding[0]);
        List<List<Integer>> children = new ArrayList<>();
        children.add(new ArrayList<>());
        List<Integer> queue = new ArrayList<>();
        queue.add(0);
        int pos = 1;
        for (int head = 0; head < queue.size(); head++) {
            int node = queue.get(head);
            int k = encoding[pos++];
            for (int j = 0; j < k; j++) {
                values.add(encoding[pos++]);
                children.add(new ArrayList<>());
                int child = values.size() - 1;
                children.get(node).add(child);
                queue.add(child);
            }
        }
        int count = 0;
        Set<Integer> path = new HashSet<>();
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int item = stack.pop();
            if (item < 0) {
                int node = ~item;
                path.remove(values.get(node));
                continue;
            }
            int v = values.get(item);
            if (path.contains(v)) continue;
            path.add(v);
            count++;
            stack.push(~item);
            for (int c : children.get(item)) stack.push(c);
        }
        return count;
    }
}
