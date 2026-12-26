class Solution {
    public int[] kWeakestRows(int[][] mat, int k) {
        int[] chosen = new int[k];
        List<Integer> remaining = new ArrayList<>();
        for (int i = 0; i < mat.length; i++) remaining.add(i);
        for (int round = 0; round < k; round++) {
            int best = -1, fewest = mat[0].length + 1;
            for (int i : remaining) {
                int guards = 0; // every cell of the row, counted again each round
                for (int cell : mat[i]) guards += cell;
                if (guards < fewest) { // on a tie the earlier row stays
                    best = i;
                    fewest = guards;
                }
            }
            chosen[round] = best;
            remaining.remove(Integer.valueOf(best));
        }
        return chosen;
    }
}
