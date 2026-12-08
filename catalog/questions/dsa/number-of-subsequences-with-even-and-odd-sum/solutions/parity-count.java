class Solution {
    public int[] countEvenOddSums(int[] arr) {
        final long MOD = 1000000007L;
        boolean hasOdd = false;
        for (int x : arr) {
            if (x % 2 != 0) {
                hasOdd = true;
                break;
            }
        }
        int e = hasOdd ? arr.length - 1 : arr.length;
        long p = 1;
        for (int i = 0; i < e; i++) p = p * 2 % MOD;
        int even = (int) ((p - 1 + MOD) % MOD);
        if (!hasOdd) return new int[]{even, 0};
        return new int[]{even, (int) p};
    }
}
