class Solution {
    public int[] indexParityGaps(int[] arr) {
        int[] totals = new int[2];
        boolean[] seen = new boolean[2];
        for (int i = 0; i < arr.length; i++) {
            int p = i % 2;
            if (!seen[p]) {
                totals[p] = arr[i];
                seen[p] = true;
            } else {
                totals[p] = Math.abs(totals[p] - arr[i]);
            }
        }
        return totals;
    }
}
