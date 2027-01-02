class Solution {
    private int[] strength;
    private int k;
    private int n;
    private boolean[] broken;
    private int[] order;    // order[i]: the strength of the lock broken after i others
    private int[] factors;  // factors[i]: the sword's factor for that lock
    private int[] minutes;  // minutes[i]: the minutes that lock takes
    private int[] sums;     // sums[i]: the minutes spent on the first i locks
    private int best;

    public int findMinimumTime(int[] strength, int k) {
        this.strength = strength;
        this.k = k;
        n = strength.length;
        broken = new boolean[n];
        order = new int[n];
        factors = new int[n];
        minutes = new int[n];
        sums = new int[n + 1];
        best = Integer.MAX_VALUE;
        breakNext(0);
        return best;
    }

    private void breakNext(int i) {
        if (i == n) {
            int total = sums[n];
            best = Math.min(best, total);
            return;
        }
        int factor = 1 + i * k;
        for (int j = 0; j < n; j++) {
            if (broken[j]) continue;
            broken[j] = true;
            order[i] = strength[j];
            factors[i] = factor;
            minutes[i] = (strength[j] + factor - 1) / factor;  // rounded up
            sums[i + 1] = sums[i] + minutes[i];
            breakNext(i + 1);
            broken[j] = false;
        }
    }
}
