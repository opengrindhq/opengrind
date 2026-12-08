class Solution {
    public int numOfSubarrays(int[] arr) {
        final long MOD = 1000000007L;
        long even = 1, odd = 0, answer = 0;
        int parity = 0;
        for (int x : arr) {
            parity ^= x % 2;
            if (parity == 1) {
                answer = (answer + even) % MOD;
                odd++;
            } else {
                answer = (answer + odd) % MOD;
                even++;
            }
        }
        return (int) answer;
    }
}
