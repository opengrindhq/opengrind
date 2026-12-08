class Solution {
    public boolean equalSideHeights(int[] values) {
        if (values[0] == -1) return true;
        int n = values.length;
        int[] left = new int[n];
        int[] right = new int[n];
        Arrays.fill(left, -1);
        Arrays.fill(right, -1);
        int[] order = new int[n];
        int head = 0, tail = 0;
        order[tail++] = 0;
        int nxt = 1;
        while (head < tail) {
            int node = order[head++];
            if (values[nxt] != -1) { left[node] = nxt; order[tail++] = nxt; }
            nxt++;
            if (values[nxt] != -1) { right[node] = nxt; order[tail++] = nxt; }
            nxt++;
        }
        return levels(left, right, left[0]) == levels(left, right, right[0]);
    }

    private int levels(int[] left, int[] right, int start) {
        if (start == -1) return 0;
        int count = 0;
        List<Integer> frontier = new ArrayList<>();
        frontier.add(start);
        while (!frontier.isEmpty()) {
            count++;
            List<Integer> next = new ArrayList<>();
            for (int x : frontier) {
                if (left[x] != -1) next.add(left[x]);
                if (right[x] != -1) next.add(right[x]);
            }
            frontier = next;
        }
        return count;
    }
}
