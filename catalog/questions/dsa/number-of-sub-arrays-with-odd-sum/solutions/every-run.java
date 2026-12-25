class Solution {
    public int numOfSubarrays(int[] arr) {
        final long MOD = 1000000007L;
        long count = 0;
        int n = arr.length;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                int total = 0;
                for (int i = start; i <= end; i++) {
                    total += arr[i];
                }
                if (total % 2 == 1) {
                    count++;
                }
            }
        }
        return (int) (count % MOD);
    }
}
