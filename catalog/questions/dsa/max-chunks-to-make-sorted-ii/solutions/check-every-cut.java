class Solution {
    public int maxChunksToSorted(int[] arr) {
        int n = arr.length;
        final int noValueAfter = Integer.MAX_VALUE;
        int chunks = 0;
        for (int i = 0; i < n; i++) {
            int leftLargest = arr[0];
            for (int j = 1; j <= i; j++) {
                leftLargest = Math.max(leftLargest, arr[j]);
            }
            int rightSmallest = noValueAfter;
            for (int j = i + 1; j < n; j++) {
                rightSmallest = Math.min(rightSmallest, arr[j]);
            }
            if (leftLargest <= rightSmallest) {
                chunks++;
            }
        }
        return chunks;
    }
}
