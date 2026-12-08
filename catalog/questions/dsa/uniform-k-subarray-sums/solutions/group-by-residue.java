class Solution {
    public int minReplacements(int[] arr, int k) {
        int kept = 0;
        for (int r = 0; r < k; r++) {
            Map<Integer, Integer> counts = new HashMap<>();
            int best = 0;
            for (int i = r; i < arr.length; i += k) {
                int c = counts.merge(arr[i], 1, Integer::sum);
                best = Math.max(best, c);
            }
            kept += best;
        }
        return arr.length - kept;
    }
}
