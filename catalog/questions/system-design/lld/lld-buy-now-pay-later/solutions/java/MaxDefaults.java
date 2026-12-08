/** Blocks an account once it has this many defaults. */
class MaxDefaults implements BlockPolicy {
    private final int maxDefaults;

    MaxDefaults(int maxDefaults) {
        this.maxDefaults = maxDefaults;
    }

    @Override
    public boolean blocks(Account account) {
        return account.defaults >= maxDefaults;
    }
}
