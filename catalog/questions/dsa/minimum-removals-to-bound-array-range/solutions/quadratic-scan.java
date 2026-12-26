class Solution {
    public int minRemovals(int[] arr, int k) {
        int[] values = arr.clone();
        Arrays.sort(values);
        int n = values.length;
        int best = 0;
        for (int left = 0; left < n; left++) {
            for (int right = left; right < n; right++) {
                // How far the value at right is above the start.
                long above = (long) values[right] - values[left];
                if (above > k) {
                    break;
                }
                int kept = right - left + 1;
                best = Math.max(best, kept);
            }
        }
        return n - best;
    }
}
