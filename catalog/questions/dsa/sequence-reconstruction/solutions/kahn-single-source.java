class Solution {
    public boolean sequenceReconstruction(int[] nums, int[][] sequences) {
        int n = nums.length;
        boolean[] seen = new boolean[n + 1];
        List<int[]> arrows = new ArrayList<>();  // one for each two neighbours inside a list: the first comes before the second
        for (int[] seq : sequences) {
            for (int j = 0; j < seq.length; j++) {
                seen[seq[j]] = true;
                if (j > 0) arrows.add(new int[] {seq[j - 1], seq[j]});
            }
        }
        // A value no list mentions is not needed, so a shorter sequence than nums exists.
        for (int value = 1; value <= n; value++) {
            if (!seen[value]) return false;
        }
        List<List<Integer>> after = new ArrayList<>();
        for (int v = 0; v <= n; v++) after.add(new ArrayList<>());
        int[] indegree = new int[n + 1];
        for (int[] arrow : arrows) {
            int a = arrow[0], b = arrow[1];
            after.get(a).add(b);
            indegree[b]++;
        }
        int[] queue = new int[n];
        int head = 0, tail = 0;
        for (int value = 1; value <= n; value++) {
            if (indegree[value] == 0) queue[tail++] = value;
        }
        while (head < tail) {
            // Two values free at once could go in either order: two shortest sequences.
            if (tail - head > 1) return false;
            int v = queue[head++];
            for (int w : after.get(v)) {
                if (--indegree[w] == 0) queue[tail++] = w;
            }
        }
        return head == n;
    }
}
