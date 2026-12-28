class Solution {
    public int countHighestScoreNodes(int[] parents) {
        int n = parents.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int i = 1; i < n; i++) children.get(parents[i]).add(i);
        // Breadth-first order: every node comes after its parent.
        int[] order = new int[n];
        int head = 0, tail = 0;
        order[tail++] = 0;
        while (head < tail) {
            int reached = order[head++];
            for (int child : children.get(reached)) order[tail++] = child;
        }
        // Going backwards, every child is finished before its parent.
        long[] size = new long[n];
        Arrays.fill(size, 1);
        for (int k = n - 1; k >= 1; k--) {
            int node = order[k];
            int parent = parents[node];
            size[parent] += size[node];
        }
        long best = 0;
        int count = 0;
        for (int removed = 0; removed < n; removed++) {
            long score = 1;
            for (int child : children.get(removed)) score *= size[child];
            long above = n - size[removed];
            if (above > 0) score *= above;  // nothing is above the root
            if (score > best) {
                best = score;
                count = 1;
            } else if (score == best) {
                count++;
            }
        }
        return count;
    }
}
