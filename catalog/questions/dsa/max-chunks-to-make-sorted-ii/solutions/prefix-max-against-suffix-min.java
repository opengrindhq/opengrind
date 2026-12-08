class Solution {
    public int maxChunksToSorted(int[] arr) {
        int n = arr.length;
        int[] smallestFrom = new int[n + 1];
        smallestFrom[n] = Integer.MAX_VALUE;
        for (int i = n - 1; i >= 0; i--) {
            smallestFrom[i] = Math.min(arr[i], smallestFrom[i + 1]);
        }
        int chunks = 0;
        int largest = -1;
        for (int i = 0; i < n; i++) {
            largest = Math.max(largest, arr[i]);
            if (largest <= smallestFrom[i + 1]) {
                chunks++;
            }
        }
        return chunks;
    }
}
