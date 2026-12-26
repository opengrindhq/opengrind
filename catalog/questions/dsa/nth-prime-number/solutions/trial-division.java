class Solution {
    public int nthPrime(int n) {
        int count = 0;
        int k = 1;
        while (count < n) {
            k++;
            boolean isPrime = true;
            int d = 2;
            while (d * d <= k) {
                if (k % d == 0) {
                    isPrime = false;
                    break;
                }
                d++;
            }
            if (isPrime) count++;
        }
        return k;
    }
}
