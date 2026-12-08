class Solution {
    public int longestShrinkingSubsequence(int[] nums) {
        final int TOP = 300;
        int[][] best = new int[TOP + 1][];  // null: value not seen yet
        int answer = 1;
        for (int w : nums) {
            int[] exact = new int[TOP + 1];
            for (int v = 1; v <= TOP; v++) {
                if (best[v] == null) continue;
                int g = Math.abs(w - v);
                exact[g] = Math.max(exact[g], best[v][g] + 1);
            }
            for (int g = 0; g <= TOP; g++) answer = Math.max(answer, exact[g]);
            int[] fresh = new int[TOP + 1];
            int running = 1;
            for (int g = TOP; g >= 0; g--) {
                running = Math.max(running, exact[g]);
                fresh[g] = running;
            }
            if (best[w] == null) {
                best[w] = fresh;
            } else {
                for (int g = 0; g <= TOP; g++) best[w][g] = Math.max(best[w][g], fresh[g]);
            }
        }
        return answer;
    }
}
