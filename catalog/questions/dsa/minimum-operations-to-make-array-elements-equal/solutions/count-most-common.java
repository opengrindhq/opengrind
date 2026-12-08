class Solution {
    public int minOperations(int[] arr) {
        Map<Integer, Integer> counts = new HashMap<>();
        int best = 0;
        for (int x : arr) {
            best = Math.max(best, counts.merge(x, 1, Integer::sum));
        }
        return arr.length - best;
    }
}
