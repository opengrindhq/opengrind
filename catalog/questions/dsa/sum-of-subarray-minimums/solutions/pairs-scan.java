class Solution {
    public int sumSubarrayMins(int[] arr) {
        long total = 0;
        int n = arr.length;
        for (int start = 0; start < n; start++) {
            int lowest = arr[start];
            for (int end = start; end < n; end++) {
                lowest = Math.min(lowest, arr[end]);
                total += lowest;
            }
        }
        return (int) (total % 1_000_000_007L);
    }
}
