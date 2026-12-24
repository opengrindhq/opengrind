class Solution {
    public int lastRemaining(int n) {
        int[] row = new int[n];
        for (int i = 0; i < n; i++) row[i] = i + 1;
        boolean fromLeft = true;
        while (row.length > 1) {
            int[] kept = new int[row.length / 2];
            // From the left, the second number stays. From the right, the second to last does.
            int start = fromLeft ? 1 : row.length % 2;
            for (int i = 0; i < kept.length; i++) kept[i] = row[start + 2 * i];
            row = kept;
            fromLeft = !fromLeft;
        }
        return row[0];
    }
}
