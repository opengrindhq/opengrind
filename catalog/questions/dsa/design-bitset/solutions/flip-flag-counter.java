class Bitset {
    private final int size;
    private final int[] bits;  // a real bit is the stored bit xor inverted
    private int inverted = 0;  // 1 when every real bit is currently flipped
    private int ones = 0;      // how many real bits are 1

    public Bitset(int size) {
        this.size = size;
        this.bits = new int[size];
    }

    private void assign(int idx, int value) {
        if ((bits[idx] ^ inverted) != value) {
            bits[idx] = value ^ inverted;
            ones += value == 1 ? 1 : -1;
        }
    }

    public void fix(int idx) {
        assign(idx, 1);
    }

    public void unfix(int idx) {
        assign(idx, 0);
    }

    public void flip() {
        inverted ^= 1;
        ones = size - ones;
    }

    public boolean all() {
        return ones == size;
    }

    public boolean one() {
        return ones > 0;
    }

    public int count() {
        return ones;
    }

    public String toString() {
        StringBuilder sb = new StringBuilder();
        for (int bit : bits) sb.append(bit ^ inverted);
        return sb.toString();
    }
}
