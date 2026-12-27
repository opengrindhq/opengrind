class Fancy {
    private static final long MOD = 1000000007L;
    // A value reads as stored * mul + add, so changing the pair changes every value at once.
    private final List<Long> stored = new ArrayList<>();
    private long mul = 1, add = 0, invMul = 1;

    private static long power(long base, long exp) {
        long result = 1;
        base %= MOD;
        while (exp > 0) {
            if ((exp & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
            exp >>= 1;
        }
        return result;
    }

    public Fancy() {}

    public void append(int val) {
        long offset = ((val - add) % MOD + MOD) % MOD;  // undo the add first, then the multiply
        stored.add(offset * invMul % MOD);
    }

    public void addAll(int inc) {
        add = (add + inc) % MOD;
    }

    public void multAll(int m) {
        mul = mul * m % MOD;
        add = add * m % MOD;
        invMul = invMul * power(m, MOD - 2) % MOD;
    }

    public int getIndex(int idx) {
        if (idx >= stored.size()) return -1;
        long raw = stored.get(idx) * mul + add;
        return (int) (raw % MOD);
    }
}
