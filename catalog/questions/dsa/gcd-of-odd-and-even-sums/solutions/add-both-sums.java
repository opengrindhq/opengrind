class Solution {
    public int oddEvenGcd(int n) {
        long oddSum = 0;
        long evenSum = 0;
        for (int i = 1; i <= n; i++) {
            long odd = 2L * i - 1;
            long even = 2L * i;
            oddSum += odd;
            evenSum += even;
        }

        long a = oddSum;
        long b = evenSum;
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return (int) a;
    }
}
