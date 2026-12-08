class Solution {
    public int largestPathValue(String colors, int[][] edges) {
        int n = colors.length();
        List<List<Integer>> out = new ArrayList<>();
        for (int v = 0; v < n; v++) out.add(new ArrayList<>());
        int[] waiting = new int[n];
        for (int[] e : edges) {
            out.get(e[0]).add(e[1]);
            waiting[e[1]]++;
        }
        // tally[v][c]: the most nodes of color c on any path that ends at v.
        int[][] tally = new int[n][26];
        List<Integer> order = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            if (waiting[v] == 0) order.add(v);
        }
        int best = 0;
        for (int head = 0; head < order.size(); head++) {
            int v = order.get(head);
            int c = colors.charAt(v) - 'a';
            tally[v][c]++;
            best = Math.max(best, tally[v][c]);
            for (int w : out.get(v)) {
                for (int k = 0; k < 26; k++) {
                    tally[w][k] = Math.max(tally[w][k], tally[v][k]);
                }
                if (--waiting[w] == 0) order.add(w);
            }
        }
        return order.size() == n ? best : -1;
    }
}
