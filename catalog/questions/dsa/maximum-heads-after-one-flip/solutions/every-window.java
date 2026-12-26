class Solution {
    public int maxHeads(int[] arr) {
        int heads = 0;
        for (int x : arr) heads += x;
        int best = 0;
        int n = arr.length;
        for (int start = 0; start < n; start++) {
            int gain = 0;
            int startBest = 0;  // the best gain from this start, or 0 for flipping nothing
            for (int end = start; end < n; end++) {
                int score = arr[end] == 1 ? -1 : 1;
                gain += score;
                startBest = Math.max(startBest, gain);
                best = Math.max(best, gain);
            }
        }
        return heads + best;
    }
}
