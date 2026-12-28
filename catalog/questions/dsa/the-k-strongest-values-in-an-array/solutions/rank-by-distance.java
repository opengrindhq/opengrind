class Solution {
    public int[] getStrongest(int[] arr, int k) {
        int[] ordered = arr.clone();
        Arrays.sort(ordered);
        int middle = (ordered.length - 1) / 2;
        int centre = ordered[middle];
        int[][] measured = new int[ordered.length][];
        for (int i = 0; i < ordered.length; i++) {
            int value = ordered[i];
            int distance = Math.abs(value - centre);
            measured[i] = new int[] {distance, value};
        }
        // Farthest first, and on a tie the bigger value first.
        int[][] ranked = measured.clone();
        Arrays.sort(ranked, (a, b) -> a[0] != b[0] ? b[0] - a[0] : b[1] - a[1]);
        int[] picked = new int[k];
        for (int i = 0; i < k; i++) {
            picked[i] = ranked[i][1];
        }
        return picked;
    }
}
