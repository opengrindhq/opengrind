class Solution {
    public int fewestInsertions(int[] target, int[] arr) {
        int m = target.length;
        // kept[j]: longest common subsequence of the values read so far and the first j of target
        int[] kept = new int[m + 1];
        int[] row = new int[m + 1];
        for (int value : arr) {
            for (int j = 1; j <= m; j++) {
                if (target[j - 1] == value) row[j] = kept[j - 1] + 1;
                else row[j] = Math.max(kept[j], row[j - 1]);
            }
            int[] spare = kept;
            kept = row;
            row = spare;
        }
        return m - kept[m];
    }
}
