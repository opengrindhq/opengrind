class Solution {
    public int minSteps(int n) {
        int[] best = new int[n + 1];  // best[v]: fewest moves from v to 1
        for (int v = 2; v <= n; v++) {
            int here = best[v - 1] + 1;
            if (v % 2 == 0) {
                int half = v / 2;
                here = Math.min(here, best[half] + 1);
            }
            if (v % 3 == 0) {
                int third = v / 3;
                here = Math.min(here, best[third] + 1);
            }
            best[v] = here;
        }
        return best[n];
    }
}
