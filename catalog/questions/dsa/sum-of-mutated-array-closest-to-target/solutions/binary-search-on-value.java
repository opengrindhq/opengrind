class Solution {
    public int findBestValue(int[] arr, int target) {
        // Find the smallest value whose total reaches the target, or the largest number if none does.
        int low = 0, high = 0;
        for (int a : arr) high = Math.max(high, a);
        while (low < high) {
            int mid = (low + high) / 2;
            long total = totalAt(arr, mid);
            if (total >= target) high = mid;
            else low = mid + 1;
        }
        // The value just below may be closer, or just as close, and then the smaller one wins.
        if (low > 0) {
            long below = totalAt(arr, low - 1);
            long belowGap = Math.abs(below - target);
            long atLow = totalAt(arr, low);
            long lowGap = Math.abs(atLow - target);
            if (belowGap <= lowGap) return low - 1;
        }
        return low;
    }

    private static long totalAt(int[] arr, int value) {
        long total = 0;
        for (int a : arr) total += Math.min(a, value);
        return total;
    }
}
