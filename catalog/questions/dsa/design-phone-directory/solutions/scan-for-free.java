class PhoneDirectory {
    // One flag per number: true while it is taken.
    private final boolean[] taken;

    public PhoneDirectory(int maxNumbers) {
        taken = new boolean[maxNumbers];
    }

    public int get() {
        for (int number = 0; number < taken.length; number++) {
            if (!taken[number]) {
                taken[number] = true;
                return number;
            }
        }
        return -1;
    }

    public boolean check(int number) {
        return !taken[number];
    }

    public void release(int number) {
        taken[number] = false;
    }
}
