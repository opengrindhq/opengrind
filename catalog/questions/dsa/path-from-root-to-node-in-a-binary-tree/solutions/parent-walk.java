class Solution {
    public List<Integer> pathToNode(int[] levels, int x) {
        Map<Integer, Integer> parent = new HashMap<>();
        parent.put(levels[0], -1); // the root has no parent
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(levels[0]);
        int idx = 1;
        while (!queue.isEmpty()) {
            int node = queue.poll();
            int left = levels[idx]; // the next unread pair is this node's
            int right = levels[idx + 1];
            for (int child : new int[]{left, right}) {
                if (child != -1) {
                    parent.put(child, node);
                    queue.add(child);
                }
            }
            idx += 2;
        }
        List<Integer> path = new ArrayList<>();
        for (int current = x; current != -1; current = parent.get(current)) {
            path.add(current);
        }
        Collections.reverse(path); // collected from x up, wanted from the root down
        return path;
    }
}
