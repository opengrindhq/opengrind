class Solution {
    public int maxDistance(int[][] arrays) {
        int best = 0;
        int low = arrays[0][0];
        int high = arrays[0][arrays[0].length - 1];
        for (int i = 1; i < arrays.length; i++) {
            // Each list is sorted, so its first value is its smallest and its last value is its largest.
            int first = arrays[i][0];
            int last = arrays[i][arrays[i].length - 1];
            int up = last - low;
            int down = high - first;
            best = Math.max(best, Math.max(up, down));
            // Update only after measuring, so this list is never paired with itself.
            low = Math.min(low, first);
            high = Math.max(high, last);
        }
        return best;
    }
}
