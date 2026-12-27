class Bank {
    private final long[] balance;

    public Bank(long[] balance) {
        this.balance = balance.clone();
    }

    private boolean exists(int account) {
        return account >= 1 && account <= balance.length;
    }

    public boolean transfer(int account1, int account2, long money) {
        if (!exists(account1) || !exists(account2)) return false;
        // Account numbers start at 1 and list positions at 0.
        int source = account1 - 1;
        int target = account2 - 1;
        if (balance[source] < money) return false;
        // Every check has passed, so both changes can be made.
        balance[source] -= money;
        balance[target] += money;
        return true;
    }

    public boolean deposit(int account, long money) {
        if (!exists(account)) return false;
        int index = account - 1;
        balance[index] += money;
        return true;
    }

    public boolean withdraw(int account, long money) {
        if (!exists(account)) return false;
        int index = account - 1;
        if (balance[index] < money) return false;
        balance[index] -= money;
        return true;
    }
}
