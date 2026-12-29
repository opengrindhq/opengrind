class Solution {
    public int minimumDistance(int[][] points) {
        int n = points.length;
        int[] sums = new int[n];
        int[] diffs = new int[n];
        for (int i = 0; i < n; i++) {
            sums[i] = points[i][0] + points[i][1];
            diffs[i] = points[i][0] - points[i][1];
        }
        int lowSum = indexOfMin(sums), highSum = indexOfMax(sums);
        int lowDiff = indexOfMin(diffs), highDiff = indexOfMax(diffs);
        // Removing a point that is not an extreme in either list leaves both spreads as they were.
        int[] candidates = {lowSum, highSum, lowDiff, highDiff};
        int best = Integer.MAX_VALUE;
        for (int removed : candidates) {
            int sumLo = Integer.MAX_VALUE, sumHi = Integer.MIN_VALUE;
            int diffLo = Integer.MAX_VALUE, diffHi = Integer.MIN_VALUE;
            for (int i = 0; i < n; i++) {
                if (i == removed) continue;
                sumLo = Math.min(sumLo, sums[i]);
                sumHi = Math.max(sumHi, sums[i]);
                diffLo = Math.min(diffLo, diffs[i]);
                diffHi = Math.max(diffHi, diffs[i]);
            }
            int sumSpread = sumHi - sumLo;
            int diffSpread = diffHi - diffLo;
            int widest = Math.max(sumSpread, diffSpread);
            best = Math.min(best, widest);
        }
        return best;
    }

    private int indexOfMax(int[] values) {
        int at = 0;
        for (int i = 1; i < values.length; i++) {
            if (values[i] > values[at]) at = i;
        }
        return at;
    }

    private int indexOfMin(int[] values) {
        int at = 0;
        for (int i = 1; i < values.length; i++) {
            if (values[i] < values[at]) at = i;
        }
        return at;
    }
}
