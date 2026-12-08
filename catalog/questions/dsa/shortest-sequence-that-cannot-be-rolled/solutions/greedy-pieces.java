class Solution {
    public int shortestMissingSequence(int[] rolls, int k) {
        boolean[] seen = new boolean[k + 1];
        int distinct = 0;
        int pieces = 0;
        for (int r : rolls) {
            if (!seen[r]) {
                seen[r] = true;
                distinct++;
            }
            if (distinct == k) {
                pieces++;
                Arrays.fill(seen, false);
                distinct = 0;
            }
        }
        return pieces + 1;
    }
}
