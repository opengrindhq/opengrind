class Solution {
    public int[] fittestRows(int[][] oxygen) {
        // First pass: one score for each row.
        int[] scores = new int[oxygen.length];
        int best = 0;
        for (int i = 0; i < oxygen.length; i++) {
            int total = 0;
            for (int v : oxygen[i]) {
                int counted = (v >= 1 && v <= 100) ? v : 0;
                total += counted;
            }
            int whole = total / 3, left = total % 3;
            int score = left == 2 ? whole + 1 : whole;  // 2 left over is past the half
            scores[i] = score;
            best = Math.max(best, score);
        }
        if (best < 70) return new int[0];
        // Second pass: every row that has the best score.
        List<Integer> rows = new ArrayList<>();
        for (int i = 0; i < scores.length; i++) {
            if (scores[i] == best) rows.add(i);
        }
        int[] result = new int[rows.size()];
        for (int k = 0; k < result.length; k++) result[k] = rows.get(k);
        return result;
    }
}
