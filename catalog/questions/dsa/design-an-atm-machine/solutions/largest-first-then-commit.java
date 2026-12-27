class ATM {
    private static final int[] VALUES = {20, 50, 100, 200, 500};
    private final int[] notes = new int[5];  // notes held of each value

    public ATM() {}

    public void deposit(int[] banknotesCount) {
        for (int i = 0; i < 5; i++) notes[i] += banknotesCount[i];
    }

    public int[] withdraw(int amount) {
        int[] taken = new int[5];
        int due = amount;
        for (int i = 4; i >= 0; i--) {
            int value = VALUES[i];
            int held = notes[i];
            int fit = due / value;  // how many notes of this value the amount still owed has room for
            int use = Math.min(held, fit);
            taken[i] = use;
            due -= use * value;
        }
        if (due > 0) return new int[]{-1};
        for (int j = 0; j < 5; j++) notes[j] -= taken[j];
        return taken;
    }
}
