class Bitset {
    private final int[] bits;

    public Bitset(int size) {
        this.bits = new int[size];
    }

    public void fix(int idx) {
        bits[idx] = 1;
    }

    public void unfix(int idx) {
        bits[idx] = 0;
    }

    public void flip() {
        for (int i = 0; i < bits.length; i++) bits[i] = 1 - bits[i];
    }

    public boolean all() {
        return count() == bits.length;
    }

    public boolean one() {
        return count() > 0;
    }

    public int count() {
        int ones = 0;
        for (int bit : bits) ones += bit;
        return ones;
    }

    public String toString() {
        StringBuilder sb = new StringBuilder();
        for (int bit : bits) sb.append(bit);
        return sb.toString();
    }
}
