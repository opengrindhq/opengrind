class Solution {
    public int oddEvenGcd(int n) {
        long a = (long) n * n;
        long b = (long) n * (n + 1);
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return (int) a;
    }
}
