class Solution {
    public int[] fittestRows(int[][] oxygen) {
        int best = -1;
        List<Integer> rows = new ArrayList<>();
        for (int i = 0; i < oxygen.length; i++) {
            int total = 0;
            for (int v : oxygen[i]) {
                if (v >= 1 && v <= 100) total += v;
            }
            int avg = (total + 1) / 3;
            if (avg > best) {
                best = avg;
                rows.clear();
                rows.add(i);
            } else if (avg == best) {
                rows.add(i);
            }
        }
        if (best < 70) return new int[0];
        int[] result = new int[rows.size()];
        for (int k = 0; k < result.length; k++) result[k] = rows.get(k);
        return result;
    }
}
