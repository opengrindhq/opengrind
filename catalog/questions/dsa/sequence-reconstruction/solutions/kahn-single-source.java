class Solution {
    public boolean sequenceReconstruction(int[] nums, int[][] sequences) {
        int n = nums.length;
        List<List<Integer>> after = new ArrayList<>();
        for (int v = 0; v <= n; v++) after.add(new ArrayList<>());
        int[] indegree = new int[n + 1];
        boolean[] seen = new boolean[n + 1];
        for (int[] seq : sequences) {
            for (int i = 0; i < seq.length; i++) {
                seen[seq[i]] = true;
                if (i > 0) {
                    after.get(seq[i - 1]).add(seq[i]);
                    indegree[seq[i]]++;
                }
            }
        }
        // A value no list mentions is not needed, so a shorter sequence than nums exists.
        for (int v = 1; v <= n; v++) {
            if (!seen[v]) return false;
        }
        int[] queue = new int[n];
        int head = 0, tail = 0;
        for (int v = 1; v <= n; v++) {
            if (indegree[v] == 0) queue[tail++] = v;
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
