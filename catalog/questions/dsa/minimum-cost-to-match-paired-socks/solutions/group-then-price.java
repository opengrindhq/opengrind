class Solution {
    public int minRepaintCost(int[] colors, int[] costs, int[][] pairs) {
        int n = colors.length;
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        for (int[] p : pairs) {
            int ra = find(parent, p[0]), rb = find(parent, p[1]);
            if (ra != rb) parent[ra] = rb;
        }
        // groups.get(root): color -> what keeping that color saves. Empty when the sock is not a root.
        List<Map<Integer, Long>> groups = new ArrayList<>();
        for (int i = 0; i < n; i++) groups.add(new HashMap<>());
        for (int i = 0; i < n; i++) {
            int root = find(parent, i);
            int color = colors[i];
            Map<Integer, Long> tally = groups.get(root);
            long saved = tally.getOrDefault(color, 0L) + costs[i];
            tally.put(color, saved);
        }
        long total = 0;
        for (Map<Integer, Long> savings : groups) {
            long whole = 0, kept = 0;
            for (long saved : savings.values()) {
                whole += saved;
                kept = Math.max(kept, saved);
            }
            long repaint = whole - kept;
            total += repaint;
        }
        return (int) total;
    }

    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
