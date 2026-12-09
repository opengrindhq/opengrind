class Expect {
    private final int val;

    public Expect(int val) {
        this.val = val;
    }

    public String toBe(int other) {
        return val == other ? "true" : "Not Equal";
    }

    public String notToBe(int other) {
        return val != other ? "true" : "Equal";
    }
}
