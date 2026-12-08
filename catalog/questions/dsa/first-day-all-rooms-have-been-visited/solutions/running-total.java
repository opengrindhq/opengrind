class Solution {
    public int firstDayBeenInAllRooms(int[] nextVisit) {
        long mod = 1_000_000_007L;
        int n = nextVisit.length;
        long[] before = new long[n + 1];
        for (int i = 0; i + 1 < n; i++) {
            long days = ((2 + before[i] - before[nextVisit[i]]) % mod + mod) % mod;
            before[i + 1] = (before[i] + days) % mod;
        }
        return (int) before[n - 1];
    }
}
