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
            int node = order[head++];
            for (int c : children.get(node)) order[tail++] = c;
        }
        // Going backwards, every child is finished before its parent.
        long[] size = new long[n];
        Arrays.fill(size, 1);
        for (int k = n - 1; k >= 1; k--) size[parents[order[k]]] += size[order[k]];
        long best = 0;
        int count = 0;
        for (int v = 0; v < n; v++) {
            long score = 1;
            for (int c : children.get(v)) score *= size[c];
            long up = n - size[v];
            if (up > 0) score *= up;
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
