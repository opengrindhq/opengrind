class Solution {
    public int maxChunksToSorted(int[] arr) {
        int n = arr.length;
        final int noValueAfter = Integer.MAX_VALUE;
        int[] smallestFrom = new int[n + 1];
        smallestFrom[n] = noValueAfter;
        for (int j = n - 1; j >= 0; j--) {
            int smallestFurther = smallestFrom[j + 1];
            smallestFrom[j] = Math.min(arr[j], smallestFurther);
        }
        int chunks = 0;
        int largest = -1;
        for (int i = 0; i < n; i++) {
            largest = Math.max(largest, arr[i]);
            int smallestAfter = smallestFrom[i + 1];
            if (largest <= smallestAfter) {
                chunks++;
            }
        }
        return chunks;
    }
}
