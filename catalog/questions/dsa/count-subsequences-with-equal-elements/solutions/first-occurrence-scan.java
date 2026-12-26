class Solution {
    public int countEqualSubsequences(int[] arr) {
        final long MOD = 1000000007L;
        long total = 0;
        for (int i = 0; i < arr.length; i++) {
            int x = arr[i];
            boolean seen = false;
            for (int j = 0; j < i; j++) {
                if (arr[j] == x) {
                    seen = true;
                    break;
                }
            }
            if (seen) continue;
            int c = 0;
            for (int y : arr) {
                if (y == x) c++;
            }
            long power = 1;
            for (int k = 0; k < c; k++) {
                power = power * 2 % MOD;
            }
            long added = power - 1;
            total = (total + added) % MOD;
        }
        return (int) total;
    }
}
