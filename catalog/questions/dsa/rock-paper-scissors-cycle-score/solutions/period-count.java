class Solution {
    public long[] cycleScore(long k, String first, String second) {
        int a = first.length(), b = second.length();
        long period = (long) a / gcd(a, b) * b;
        long[] cycle = tally(first, second, period);
        long[] leftover = tally(first, second, k % period);
        long full = k / period;
        return new long[] {full * cycle[0] + leftover[0], full * cycle[1] + leftover[1]};
    }

    private static int gcd(int x, int y) {
        return y == 0 ? x : gcd(y, x % y);
    }

    private static long[] tally(String first, String second, long count) {
        int a = first.length(), b = second.length();
        long[] wins = new long[2];
        for (long game = 0; game < count; game++) {
            char x = first.charAt((int) (game % a));
            char y = second.charAt((int) (game % b));
            if (x == y) continue;
            boolean firstBeats = (x == 'R' && y == 'S') || (x == 'S' && y == 'P') || (x == 'P' && y == 'R');
            wins[firstBeats ? 0 : 1]++;
        }
        return wins;
    }
}
