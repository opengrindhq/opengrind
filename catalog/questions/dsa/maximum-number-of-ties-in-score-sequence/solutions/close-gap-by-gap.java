class Solution {
    public int maxTies(int[] a, int[] b) {
        int ties = 0;
        int last = -1;
        int prevA = 0, prevB = 0;
        for (int i = 0; i < a.length; i++) {
            int low = Math.max(Math.max(prevA, prevB), last + 1);
            int high = Math.min(a[i], b[i]);
            if (high >= low) {
                ties += high - low + 1;
                last = high;
            }
            prevA = a[i];
            prevB = b[i];
        }
        return ties;
    }
}
