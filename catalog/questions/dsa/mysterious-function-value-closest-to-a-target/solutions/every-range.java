class Solution {
    public int closestToTarget(int[] arr, int target) {
        int best = Math.abs(arr[0] - target);
        for (int end = 0; end < arr.length; end++) {
            int value = arr[end];
            for (int start = end; start >= 0; start--) {
                value &= arr[start];  // the AND of the range from start to end
                int gap = Math.abs(value - target);
                best = Math.min(best, gap);
            }
        }
        return best;
    }
}
