class Solution {
    public String setGameWinner(int[] values) {
        long g = 0, biggest = 0;
        for (int v : values) {
            g = gcd(g, v);
            biggest = Math.max(biggest, v);
        }
        // The finished set is every multiple of g up to the largest value; each move adds one of them.
        long finished = biggest / g;
        long moves = finished - values.length;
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
