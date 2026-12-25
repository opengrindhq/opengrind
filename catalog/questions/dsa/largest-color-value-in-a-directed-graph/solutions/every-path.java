class Solution {
    private String colors;
    private List<List<Integer>> out;
    private boolean[] onPath;
    private int[] counts;
    private int best;
    private boolean loop;

    public int largestPathValue(String colors, int[][] edges) {
        int n = colors.length();
        this.colors = colors;
        out = new ArrayList<>();
        for (int v = 0; v < n; v++) out.add(new ArrayList<>());
        for (int[] e : edges) out.get(e[0]).add(e[1]);
        onPath = new boolean[n];
        counts = new int[26];
        best = 0;
        loop = false;
        for (int s = 0; s < n; s++) {
            walk(s);
            if (loop) return -1;
        }
        return best;
    }

    private void walk(int v) {
        if (onPath[v]) {
            loop = true;
            return;
        }
        onPath[v] = true;
        int c = colors.charAt(v) - 'a';
        // same: how many nodes on this walk share v's color, v included.
        int same = counts[c] + 1;
        counts[c] = same;
        best = Math.max(best, same);
        for (int w : out.get(v)) {
            walk(w);
            if (loop) break;
        }
        counts[c]--;
        onPath[v] = false;
    }
}
