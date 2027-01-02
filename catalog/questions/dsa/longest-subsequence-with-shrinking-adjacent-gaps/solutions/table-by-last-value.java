import java.util.Arrays;

class Solution {
    public int longestShrinkingSubsequence(int[] nums) {
        int top = 0;
        for (int w : nums) top = Math.max(top, w);
        // best[v][g]: longest chain ending on value v that can take a next gap of g,
        // so its last gap is at least g. null: v not seen yet.
        int[][] best = new int[top + 1][];
        int answer = 1;
        for (int w : nums) {
            // exact[g]: longest chain ending at this pick whose last gap is exactly g.
            int[] exact = new int[top + 1];
            for (int v = 1; v <= top; v++) {
                if (best[v] == null) continue;
                int[] row = best[v];
                int gap = Math.abs(w - v);
                int length = row[gap] + 1;
                exact[gap] = Math.max(exact[gap], length);
            }
            int[] fresh = new int[top + 1];
            Arrays.fill(fresh, 1);  // this pick alone takes any gap
            // no gap is larger than top - 1
            for (int g = top - 1; g >= 0; g--) fresh[g] = Math.max(fresh[g + 1], exact[g]);
            if (best[w] == null) {
                best[w] = fresh;
            } else {
                for (int g = 0; g <= top; g++) best[w][g] = Math.max(best[w][g], fresh[g]);
            }
            int longest = best[w][0];  // every chain can take a gap of 0
            answer = Math.max(answer, longest);
        }
        return answer;
    }
}
