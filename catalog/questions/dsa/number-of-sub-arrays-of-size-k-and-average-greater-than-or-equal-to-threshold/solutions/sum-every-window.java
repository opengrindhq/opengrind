class Solution {
    public int numOfSubarrays(int[] arr, int k, int threshold) {
        // A run's average is at least threshold exactly when its sum is at least k * threshold.
        long target = (long) k * threshold;
        int count = 0;
        for (int start = 0; start + k <= arr.length; start++) {
            long total = 0;  // every number of this run, from scratch
            for (int j = start; j < start + k; j++) total += arr[j];
            if (total >= target) count++;
        }
        return count;
    }
}
