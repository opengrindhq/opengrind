class Solution {
    public int countClosedWalks(int n) {
        final long MOD = 1000000007L;
        long atO = 1, atOther = 0;
        for (int i = 0; i < n; i++) {
            long nextO = (3 * atOther) % MOD;
            long nextOther = (atO + 2 * atOther) % MOD;
            atO = nextO;
            atOther = nextOther;
        }
        return (int) atO;
    }
}
