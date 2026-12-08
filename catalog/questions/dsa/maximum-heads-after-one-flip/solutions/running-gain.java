class Solution {
    public int maxHeads(int[] arr) {
        int heads = 0;
        for (int x : arr) heads += x;
        int best = 0, run = 0;
        for (int x : arr) {
            run = Math.max(0, run + (x == 1 ? -1 : 1));
            best = Math.max(best, run);
        }
        return heads + best;
    }
}
