class Solution {
    public int nthSuperUglyNumber(int n, int[] primes) {
        int count = 0;
        int x = 0;
        while (count < n) {
            x++;
            int rest = x;
            for (int prime : primes) {
                while (rest % prime == 0) rest /= prime;
            }
            if (rest == 1) count++;
        }
        return x;
    }
}
