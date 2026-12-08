/** The usual rule: equal powers of two merge into their sum. */
class Doubling implements MergeRule {
    public boolean isTile(int value) {
        return value >= 2 && value <= 65536 && (value & (value - 1)) == 0;
    }

    public boolean merges(int a, int b) {
        return a == b;
    }

    public int result(int a, int b) {
        return a + b;
    }
}
