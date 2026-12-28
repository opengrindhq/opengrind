class Solution {
    public int minReplacements(int[] arr, int k) {
        int kept = 0;
        for (int r = 0; r < k; r++) {
            Map<Integer, Integer> counts = new HashMap<>();
            int common = arr[r];
            for (int i = r; i < arr.length; i += k) {
                int x = arr[i];
                counts.merge(x, 1, Integer::sum);
                if (counts.get(x) > counts.get(common)) common = x;
            }
            int best = counts.get(common);
            kept += best;
        }
        return arr.length - kept;
    }
}
