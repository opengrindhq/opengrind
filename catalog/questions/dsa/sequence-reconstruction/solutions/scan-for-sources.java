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
        boolean[] placed = new boolean[n + 1];
        List<Integer> order = new ArrayList<>();
        for (int round = 0; round < n; round++) {
            // Look through every value still waiting for the ones with no arrow left into them.
            List<Integer> waiting = new ArrayList<>();
            for (int value = 1; value <= n; value++) {
                if (!placed[value]) waiting.add(value);
            }
            List<Integer> free = new ArrayList<>();
            for (int value : waiting) {
                if (indegree[value] == 0) free.add(value);
            }
            if (free.size() != 1) return false;
            int v = free.get(0);
            placed[v] = true;
            order.add(v);
            for (int w : after.get(v)) indegree[w]--;
        }
        return true;
    }
}
