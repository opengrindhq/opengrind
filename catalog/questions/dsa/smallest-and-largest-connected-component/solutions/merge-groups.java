class Solution {
    private int find(Map<Integer, Integer> parent, int x) {
        while (parent.get(x) != x) {
            parent.put(x, parent.get(parent.get(x)));
            x = parent.get(x);
        }
        return x;
    }

    public int[] componentSizeRange(int[][] edges) {
        Map<Integer, Integer> parent = new HashMap<>();
        Map<Integer, Integer> size = new HashMap<>();
        for (int[] e : edges) {
            int u = e[0], v = e[1];
            for (int w : new int[]{u, v}) {
                if (!parent.containsKey(w)) {
                    parent.put(w, w);
                    size.put(w, 1);
                }
            }
            int ru = find(parent, u), rv = find(parent, v);
            if (ru != rv) {
                if (size.get(ru) < size.get(rv)) {
                    int t = ru;
                    ru = rv;
                    rv = t;
                }
                parent.put(rv, ru);
                size.put(ru, size.get(ru) + size.get(rv));
            }
        }
        int lo = Integer.MAX_VALUE, hi = 0;
        for (int w : parent.keySet()) {
            if (parent.get(w) == w && size.get(w) >= 2) {
                lo = Math.min(lo, size.get(w));
                hi = Math.max(hi, size.get(w));
            }
        }
        return new int[]{lo, hi};
    }
}
