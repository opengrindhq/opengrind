class Solution {
    public int minOperations(int[] arr) {
        Map<Integer, Integer> counts = new HashMap<>();
        int best = 0;
        for (int x : arr) {
            int c = counts.merge(x, 1, Integer::sum);
            best = Math.max(best, c);
        }
        // Keep the copies of the most common value. Change every other element once.
        return arr.length - best;
    }
}
