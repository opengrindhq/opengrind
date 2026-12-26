class Solution {
    public int numOfSubarrays(int[] arr) {
        final long MOD = 1000000007L;
        long even = 1, odd = 0, answer = 0;
        int parity = 0;
        for (int x : arr) {
            parity ^= x % 2;
            long found;
            if (parity == 1) {
                found = even;
                odd++;
            } else {
                found = odd;
                even++;
            }
            answer = (answer + found) % MOD;
        }
        return (int) answer;
    }
}
