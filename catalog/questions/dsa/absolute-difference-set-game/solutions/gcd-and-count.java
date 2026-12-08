class Solution {
    public String setGameWinner(int[] values) {
        long g = 0, biggest = 0;
        for (int v : values) {
            g = gcd(g, v);
            biggest = Math.max(biggest, v);
        }
        long moves = biggest / g - values.length;
        return moves % 2 == 1 ? "Alice" : "Bob";
    }

    private static long gcd(long a, long b) {
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
