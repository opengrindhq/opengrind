class Bank {
    private final long[] balance;

    public Bank(long[] balance) {
        this.balance = balance.clone();
    }

    private boolean exists(int account) {
        return account >= 1 && account <= balance.length;
    }

    public boolean transfer(int account1, int account2, long money) {
        if (!exists(account1) || !exists(account2) || balance[account1 - 1] < money) return false;
        balance[account1 - 1] -= money;
        balance[account2 - 1] += money;
        return true;
    }

    public boolean deposit(int account, long money) {
        if (!exists(account)) return false;
        balance[account - 1] += money;
        return true;
    }

    public boolean withdraw(int account, long money) {
        if (!exists(account) || balance[account - 1] < money) return false;
        balance[account - 1] -= money;
        return true;
    }
}
