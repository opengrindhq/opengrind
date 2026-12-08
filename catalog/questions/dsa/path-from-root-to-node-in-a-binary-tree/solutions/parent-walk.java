class Solution {
    public List<Integer> pathToNode(int[] levels, int x) {
        Map<Integer, Integer> parent = new HashMap<>();
        parent.put(levels[0], -1);
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(levels[0]);
        int idx = 1;
        while (!queue.isEmpty()) {
            int node = queue.poll();
            for (int k = 0; k < 2; k++) {
                int child = levels[idx + k];
                if (child != -1) {
                    parent.put(child, node);
                    queue.add(child);
                }
            }
            idx += 2;
        }
        List<Integer> path = new ArrayList<>();
        for (int node = x; node != -1; node = parent.get(node)) {
            path.add(node);
        }
        Collections.reverse(path);
        return path;
    }
}
