class Solution {
    public int findBestValue(int[] arr, int target) {
        long high = 0;
        for (int a : arr) high = Math.max(high, a);
        long low = 0;
        while (low < high) {
            long mid = (low + high) / 2;
            if (totalAt(arr, mid) >= target) high = mid;
            else low = mid + 1;
        }
        if (low > 0 && Math.abs(totalAt(arr, low - 1) - target) <= Math.abs(totalAt(arr, low) - target)) {
            return (int) (low - 1);
        }
        return (int) low;
    }

    private static long totalAt(int[] arr, long value) {
        long total = 0;
        for (int a : arr) total += Math.min(a, value);
        return total;
    }
}
