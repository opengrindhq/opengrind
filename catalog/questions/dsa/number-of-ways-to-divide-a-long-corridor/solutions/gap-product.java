class Solution {
    public int numberOfWays(String corridor) {
        final long MOD = 1_000_000_007L;
        int seats = 0, plants = 0;
        long ways = 1;
        for (char c : corridor.toCharArray()) {
            if (c == 'P') {
                plants++;
                continue;
            }
            if (seats > 0 && seats % 2 == 0) {
                int places = plants + 1;
                ways = ways * places % MOD;
            }
            seats++;
            plants = 0;
        }
        if (seats == 0 || seats % 2 == 1) return 0;
        return (int) ways;
    }
}
