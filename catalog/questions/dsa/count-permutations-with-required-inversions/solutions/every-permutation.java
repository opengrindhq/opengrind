class Solution {
    private static final int MOD = 1000000007;
    private int count = 0;

    public int numberOfPermutations(int n, int[][] requirements) {
        count = 0;
        place(0, new int[n], new boolean[n], requirements);
        return count;
    }

    private void place(int size, int[] perm, boolean[] used, int[][] requirements) {
        if (size == perm.length) {
            check(perm, requirements);
            return;
        }
        for (int value = 0; value < perm.length; value++) {
            if (used[value]) continue;
            used[value] = true;
            perm[size] = value;
            place(size + 1, perm, used, requirements);
            used[value] = false;
        }
    }

    private void check(int[] perm, int[][] requirements) {
        int n = perm.length;
        // soFar[i] is how many inversions the values up to position i have.
        int[] soFar = new int[n];
        int inversions = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                if (perm[j] > perm[i]) inversions++;
            }
            soFar[i] = inversions;
        }
        boolean fits = true;
        for (int[] r : requirements) {
            if (soFar[r[0]] != r[1]) fits = false;
        }
        if (fits) count = (count + 1) % MOD;
    }
}
