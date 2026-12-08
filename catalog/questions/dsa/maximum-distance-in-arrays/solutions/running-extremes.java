class Solution {
    public int maxDistance(int[][] arrays) {
        int best = 0;
        int low = arrays[0][0];
        int high = arrays[0][arrays[0].length - 1];
        for (int i = 1; i < arrays.length; i++) {
            int[] arr = arrays[i];
            int last = arr[arr.length - 1];
            best = Math.max(best, Math.max(last - low, high - arr[0]));
            low = Math.min(low, arr[0]);
            high = Math.max(high, last);
        }
        return best;
    }
}
